using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderEvents;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacks;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Mapster;
using Mapsy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Xml;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class OrderSharedService(IGlobalCustomerRepository repository,
        IUserContext userContext,
        ICarrierPlateformRepository carrierPlateformRepository,
        IReturnService returnService,
        IToolsService toolsService,
        IHttpXmlRequestService httpXmlRequestService,
        IWebHostEnvironment env,
        IConfiguration configuration) : IOrderSharedService
    {
        public async Task<GetOrdersResult?> GetOrderRetailAsync(GetByOrderNumberQuery query, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;

            CustomerOrderEFQueryResult? orderData = await repository.GetSqlQuery<CustomerOrderEFQueryResult>(OrderQueries.SQL_ORDER_RETAIL_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", query.OrderNumber))
                .AsNoTracking()
                .FirstOrDefaultAsync(ctx);

            if (orderData == null) return null;

            GetOrdersResult ordersResult = orderData.Adapt<GetOrdersResult>();
            ordersResult.DeliveryAddress = orderData.Adapt<DeliveryAddressResult>();
            ordersResult.BillingAttribute = orderData.Adapt<BillingAttributeResult>();

            return ordersResult;
        }

        public async Task<bool> ValidateCarrierCodeAsync(ValidateCarrierCodeRequest request, CancellationToken cancellationToken = default)
        => await repository.GetSqlQuery<string>(OrderQueries.SQL_CARRIER_CODE_VALIDATE_GET,
                new MySqlParameter("CustomerId", request.CustomerId),
                new MySqlParameter("Code", request.CarrierCode),
                new MySqlParameter("CountryCode", request.CountryCode),
                new MySqlParameter("ProductsWeight", request.ProductsWeight),
                new MySqlParameter("ProductsAmount", request.ProductsAmount),
                new MySqlParameter("ZipCode", request.ZipCode),
                new MySqlParameter("PhoneFlag", request.PhoneFlag),
                new MySqlParameter("ProductNatureId", request.ProductNatureId),
                new MySqlParameter("OrderNatureId", request.OrderNatureId),
                new MySqlParameter("BrandId", request.BrandId)
            ).AnyAsync(cancellationToken);

        public async Task<string> GetCarrierCodeAsync(int customerId, string carrierServiceCode, string countryCode, decimal productsWeight, decimal productsAmount, string zipCode, int phoneFlag, int productNatureId, int orderNatureId, int brandId, CancellationToken cancellationToken = default)
        => await repository.GetSqlQuery<string>(OrderQueries.SQL_CARRIER_CODE_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("Code", carrierServiceCode),
                new MySqlParameter("CountryCode", countryCode),
                new MySqlParameter("ProductsWeight", productsWeight),
                new MySqlParameter("ProductsAmount", productsAmount),
                new MySqlParameter("ZipCode", zipCode),
                new MySqlParameter("PhoneFlag", phoneFlag),
                new MySqlParameter("ProductNatureId", productNatureId),
                new MySqlParameter("OrderNatureId", orderNatureId),
                new MySqlParameter("BrandId", brandId)).FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<Result> GetPacksAsync(GetPacksQuery query, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            GetOrdersResult? customerOrderResult = await GetOrderRetailAsync(new GetByOrderNumberQuery { OrderNumber = query.OrderNumber }, ctx);
            customerOrderResult!.Lines = await GetOrderLinesAsync(new GetOrderLinesQuery { OrderNumber = query.OrderNumber }, ctx);
            customerOrderResult.Events = await GetOrderEventsAsync(new GetOrderEventsQuery { OrderNumber = query.OrderNumber }, ctx);
            List<GetPacksResult> result = await repository.GetSqlQuery<GetPacksResult>(OrderQueries.SQL_ORDER_PACK_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", query.OrderNumber)).ToListAsync(ctx);

            foreach (GetPacksResult? pack in result)
            {
                if (pack.PackNumber?.StartsWith("RET", StringComparison.InvariantCulture) == true)
                {
                    pack.State = string.Empty;
                    pack.Poids = 0;
                    pack.PackAmount = 0;
                    pack.MasterPackId = 0;
                    pack.TruckId = 0;
                }

                string currentTrackingUrl = pack.TrackingUrl ?? string.Empty;
                string trackingNumber = pack.TrackingNumber;
                if (!string.IsNullOrWhiteSpace(currentTrackingUrl))
                {
                    pack.TrackingNumberLink = $"<a href=\"{currentTrackingUrl}\" target=\"_blank\"><u>{trackingNumber}</u></a>";
                    await UpdateTrackingUrlAsync(pack, customerId, query.OrderNumber, customerOrderResult, cancellationToken: ctx);
                }
                if (customerOrderResult.CarrierCode == "96" &&
                    !string.IsNullOrEmpty(trackingNumber) &&
                    trackingNumber.Length > 15 &&
                    customerOrderResult.CustomerCarrierParameters?.Count > 0)
                {
                    pack.TrackingNumberLink = OrderHelper.FormatGlsInternalUrl(trackingNumber, customerOrderResult);
                }

                await UpdatePackAmountAsync(pack, customerOrderResult, customerId, ctx);
                await UpdatePodAsync(pack, customerOrderResult, ctx);
            }

            return Result.Success(result);
        }

        public async Task<List<OrderLineResult>> GetOrderLinesAsync(GetOrderLinesQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<OrderLineEFQueryResult> result = await repository
                .GetSqlQuery<OrderLineEFQueryResult>(OrderQueries.SQL_ORDER_LINE_GLOBAL_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", query.OrderNumber))
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            List<OrderLineResult> data = result.AdaptTo<List<OrderLineResult>>();

            return data;
        }

        public async Task<List<EventResult>> GetOrderEventsAsync(GetOrderEventsQuery query, CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                userContext.CustomerId,
                query.OrderNumber,
                LanguageId = userContext.Language == "en" ? 2 : 1,
            };

            List<EventResult>? result = await repository.GetSqlQuery<EventResult>(OrderQueries.SQL_ORDER_EVENT_GET,
                new MySqlParameter("CustomerId", parameters.CustomerId),
                new MySqlParameter("OrderNumber", parameters.OrderNumber),
                new MySqlParameter("LanguageId", parameters.LanguageId))
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            if (result != null)
            {
                if (userContext.IsSuperAdmin)
                {
                    result = result.Where(eventEntity => eventEntity.Code != "5").ToList();
                }
                result = result.OrderByDescending(eventEntity => eventEntity.Date).ToList();
            }

            return result ?? [];
        }

        private async Task UpdateTrackingUrlAsync(GetPacksResult pack,
            int customerId,
            string orderNumber,
            GetOrdersResult customerOrder,
            CancellationToken cancellationToken = default)
        {
            if (pack.TrackingUrl!.Contains(AppConsts.OrderConsts.ESCHENKER, StringComparison.InvariantCultureIgnoreCase))
            {
                string code = await returnService.GetCustomerCodeByIdAsync(customerId);
                if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(orderNumber))
                    pack.TrackingUrl = pack.TrackingUrl.Replace("{2}", code + orderNumber, StringComparison.InvariantCultureIgnoreCase);
            }
            else if (pack.TrackingUrl.Contains(AppConsts.OrderConsts.PAAK, StringComparison.InvariantCultureIgnoreCase))
            {
                pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, $"{customerOrder.BrandCode}-{orderNumber}", customerOrder.DeliveryAddress.ZipCode);
            }
            else if (pack.TrackingUrl.Contains(AppConsts.OrderConsts.REF_01, StringComparison.InvariantCultureIgnoreCase))
            {
                Domain.Models.CarrierPlateform.Pack? platPack = await carrierPlateformRepository
                    .GetQuery<Domain.Models.CarrierPlateform.Pack>()
                    .FirstOrDefaultAsync(p => p.PackNumber == pack.PackNumber, cancellationToken);

                if (platPack != null)
                    pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, platPack.AccountCode, pack.TrackingNumber);
            }
            else if (pack.TrackingUrl.Contains(AppConsts.OrderConsts.SEUR_URL, StringComparison.InvariantCultureIgnoreCase))
            {
                string date = pack.ShippingDate?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) ?? DateTime.Now.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
                pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, pack.TrackingNumber, date);
            }
            else if (pack.TrackingUrl.Contains("{4}", StringComparison.InvariantCultureIgnoreCase))
            {
                string? secondary = await carrierPlateformRepository
                    .GetQuery<Domain.Models.CarrierPlateform.Pack>()
                    .Where(p => p.PackNumber == pack.PackNumber && p.TrackingNumber == pack.TrackingNumber)
                    .Select(p => p.SecondaryTrackingNumber)
                    .FirstOrDefaultAsync(cancellationToken);

                pack.TrackingUrl = pack.TrackingUrl.Replace("{4}", secondary, StringComparison.InvariantCultureIgnoreCase);
            }
            else if (pack.TrackingUrl.Contains("{2}", StringComparison.InvariantCultureIgnoreCase))
            {
                pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, "130", "LA74SE91C1", orderNumber);
            }
            else if (pack.TrackingUrl.Contains("{1}", StringComparison.InvariantCultureIgnoreCase))
            {
                pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, pack.TrackingNumber, customerOrder.DeliveryAddress.ZipCode);
            }
            else if (pack.TrackingUrl.Contains("{5}", StringComparison.InvariantCultureIgnoreCase))
            {
                pack.TrackingUrl = pack.TrackingUrl.Replace("{5}", customerOrder.DeliveryAddress.ZipCode, StringComparison.InvariantCultureIgnoreCase)
                                                   .Replace("{0}", pack.TrackingNumber, StringComparison.InvariantCultureIgnoreCase);
            }
            else
            {
                pack.TrackingUrl = string.Format(CultureInfo.InvariantCulture, pack.TrackingUrl, pack.TrackingNumber);
            }
        }

        private async Task UpdatePackAmountAsync(GetPacksResult pack, GetOrdersResult order, int customerId, CancellationToken cancellationToken = default)
        {
            var packRetails = await repository
                .GetQuery<PackRetail>()
                .Where(p => p.CustomerId == customerId && p.PackNumber == pack.PackNumber)
                .Select(x => new { x.ProductCode, x.Quantity })
                .ToListAsync(cancellationToken);

            foreach (var retail in packRetails)
            {
                OrderLineResult? line = order.Lines.FirstOrDefault(x => x.Code == retail.ProductCode);
                if (line != null)
                {
                    pack.PackAmount += line.UnitPriceTTC * retail.Quantity;
                }
            }
        }

        private async Task UpdatePodAsync(GetPacksResult packsResult, GetOrdersResult order, CancellationToken cancellationToken = default)
        {
            if (order.Events.Any(x => x.StateGlobal == "2") && !string.IsNullOrEmpty(packsResult.ShippingMode))
            {
                Carrier? carrier = await repository
                    .GetQuery<Carrier>()
                    .FirstOrDefaultAsync(c => c.CarrierCode == packsResult.ShippingMode, cancellationToken);
                if (carrier?.Pod ?? false)
                {
                    string accountCode = string.Empty;
                    Domain.Models.CarrierPlateform.Pack? pack = await carrierPlateformRepository
                        .GetQuery<Domain.Models.CarrierPlateform.Pack>()
                        .FirstOrDefaultAsync(p => p.TrackingNumber == packsResult.TrackingNumber, cancellationToken);
                    packsResult.TrackingNumber = pack?.TrackingNumber;
                    if (pack != null && !string.IsNullOrEmpty(pack.AccountCode))
                    {
                        accountCode = pack.AccountCode.Trim();
                    }
                    packsResult.Pod = await GetChronopostProofOfDeliveryAsync(pack.TrackingNumber, accountCode);
                }
            }
        }

        private async Task<string> GetChronopostProofOfDeliveryAsync(string tracking, string accountCode)
        {
            List<ItemListResult> list = new List<ItemListResult>() {
                new("56505401", "323322"),
                new("14442803", "947848"),
                new("14443103", "316612"),
                new("14139703", "205501"),
                new("14754603", "865568"),
                new("44236601", "765556"),
                new("49194203", "032222"),
                new("55442701", "053763"),
                new("84387400", "961059")
            };

            if (!string.IsNullOrEmpty(accountCode))
            {
                list = list.Where(x => x.Label == accountCode).ToList();
            }

            string proof = string.Empty;
            foreach (ItemListResult item in list)
            {
                Dictionary<string, string> queryParams = new Dictionary<string, string>
                {
                    ["accountNumber"] = item.Label,
                    ["password"] = item.Id,
                    ["language"] = "fr_FR",
                    ["skybillNumber"] = tracking,
                    ["pdf"] = "true"
                };

                Result result = await httpXmlRequestService.GetXmlAsync(configuration["CrossdeskApiUrls:ChronopostSearchPod"]!, queryParams);

                if (!result.IsSuccess)
                    continue;

                XmlDocument xmlDoc = (XmlDocument)result.Data!;
                XmlNodeList nodes = xmlDoc.GetElementsByTagName("return");

                foreach (XmlNode node in nodes)
                {
                    if (node["pod"] != null)
                    {
                        proof = node["pod"]!.InnerText;
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(proof))
                    break;
            }
            if (!string.IsNullOrEmpty(proof))
            {
                string fileName = $"proof_{tracking}.pdf";
                string tempPath = Path.Combine(env.WebRootPath ?? env.ContentRootPath, "temp");
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);

                string filePath = Path.Combine(tempPath, fileName);
                await File.WriteAllBytesAsync(filePath, Convert.FromBase64String(proof));

                return $"/temp/{fileName}";
            }
            return "-";
        }
    }
}
