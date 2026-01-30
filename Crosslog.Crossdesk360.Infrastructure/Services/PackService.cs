using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetPackProductDetail;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacks;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacksForClaim;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CrossFlow;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Xml;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PackService(IGlobalCustomerRepository repository,
        IUserContext userContext,
        IExpeditionService expeditionService,
        IOrderSharedService orderSharedService,
        ICrossFlowRepository crossFlowRepository,
        ICrossPrestashopService crossPrestashopService,
        IProductService productService,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IPrinterService printerService,
        IAuthService authService,
        IParcelingService parcelingService) : IPackService
    {
        public async Task<List<string>> GetPackNumbersAsync(int customerId, string orderNumber, CancellationToken ctx = default)
             => await repository
                .GetQuery<Pack>()
                .Where(p => p.CustomerId == customerId && p.OrderNumber == orderNumber)
                .Select(p => p.PackNumber)
                .ToListAsync(ctx);

        public async Task DeletePackRetailByPackNumbersAsync(int customerId,
            IReadOnlyList<string> packNumbers, CancellationToken ctx = default)
                => await repository
                .GetQuery<PackRetail>()
                .Where(pr => pr.CustomerId == customerId && packNumbers.Contains(pr.PackNumber))
                .ExecuteDeleteAsync(ctx);

        public async Task DeletePackByNumberAsync(int customerId, IReadOnlyList<string> packNumbers, CancellationToken ctx = default)
            => await repository
                .GetQuery<Pack>()
                .Where(p => p.CustomerId == customerId && packNumbers.Contains(p.PackNumber))
                .ExecuteDeleteAsync(ctx);

        public async Task DeletePackReturnsAsync(int customerId, string orderNumber, CancellationToken ctx = default)
                => await repository
                .GetQuery<PackReturn>()
                .Where(pr => pr.CustomerId == customerId && pr.OrderNumber == orderNumber)
                .ExecuteDeleteAsync(ctx);

        public async Task<List<ClaimRetailResult>> GetPacksForClaimAsync(GetPacksForClaimQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<PackResult> packs = ((await orderSharedService.GetPacksAsync(new GetPacksQuery { OrderNumber = query.OrderNumber }, cancellationToken)).Data as List<PackResult>)!;
            List<PackResult> returnPacks = await expeditionService.GetReturnPacksAsync(customerId, query.OrderNumber, cancellationToken);

            IEnumerable<PackResult> allPacks = returnPacks.Concat(packs ?? new List<PackResult>());

            List<ClaimRetailResult> claimRetails = allPacks.Select(pack => new ClaimRetailResult
            {
                TrackingNumber = pack.TrackingNumber,
                PackNumber = pack.PackNumber,
                DeclaredAmount = pack.PackAmount ?? 0,
                PackId = pack.PackId
            }).ToList();

            return claimRetails;
        }

        public async Task<List<PackResult>> GetOrderPacksAsync(string orderNumber, int customerId, CancellationToken ctx)
        {
            List<GetPacksResult> result = await repository.GetSqlQuery<GetPacksResult>(
                OrderQueries.SQL_ORDER_PACK_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", orderNumber)
            ).ToListAsync(ctx);

            var mapped = result.Select(p => new PackResult
            {
                PackNumber = p.PackNumber,
                TrackingNumber = p.TrackingNumber,
                TrackingNumberLink = p.TrackingNumberLink,
                PackStateLabel = p.PackStateLabel,
                TrackingUrl = p.TrackingUrl,
                CarrierName = p.CarrierName,
                ParcelId = p.ParcelId.HasValue ? Guid.Parse(p.ParcelId.Value.ToString(CultureInfo.InvariantCulture)) : null,
                ParcelIdText = p.ParcelIdText,
                ParcelBarCode = p.ParcelBarCode,
                State = p.State,
                Poids = p.Poids,
                PoidsTransporteur = p.PoidsTransporteur,
                PackAmount = p.PackAmount,
                InsuranceValue = p.InsuranceValue,
                MasterPackId = p.MasterPackId ?? 0,
                TruckId = p.TruckId ?? 0,
                Counter = p.Counter,
                ShippingDate = p.ShippingDate,
                ShippingMode = p.ShippingMode,
                ShippingName = p.ShippingName,
                HouseAirWaybillId = p.HouseAirWaybillId,
                CustomsState = p.CustomsState,
                MasterAirWaybillId = p.MasterAirWaybillId,
                MasterAirWaybillCode = p.MasterAirWaybillCode,
                HouseAirWaybillCode = p.HouseAirWaybillCode,
                HouseAirWaybillBookingNumber = p.HouseAirWaybillBookingNumber,
                PackInformation1 = p.PackInformation1,
                PackInformation2 = p.PackInformation2,
                PackInformation3 = p.PackInformation3,
                ReturnCreatedDate = p.ReturnCreatedDate,
                ReturnUsageDate = p.ReturnUsageDate,
                ReturnDeliveryDate = p.ReturnDeliveryDate,
                PackId = p.PackId,
                Pod = p.Pod?.ToString(),
                PackRetailEntities = p.PackRetailEntities is List<PackResult.PackRetailResult> entities
                                        ? entities
                                        : new List<PackResult.PackRetailResult>()
            }).ToList();

            return mapped;
        }

        public async Task<int?> GetPackIdByNumberAsync(string packNumber, int customerId, CancellationToken cancellationToken = default)
            => await repository.GetQuery<Pack>()
                .Where(p => p.PackNumber == packNumber && p.CustomerId == customerId)
                .Select(p => p.PackId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<int?> GetPackIdByTrackingNumberAsync(string trackingNumber, int customerId, CancellationToken cancellationToken)
            => await repository.GetQuery<Pack>()
                .Where(p => p.TrackingNumber == trackingNumber && p.CustomerId == customerId)
                .Select(p => p.PackId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<int?> GetReturnPackIdByNumberAsync(string packNumber, int customerId, CancellationToken cancellationToken)
            => await repository.GetQuery<PackReturn>()
                .Where(p => p.PackNumber == packNumber && p.CustomerId == customerId)
                .Select(x => x.PackReturnId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<int?> GetReturnPackIdByTrackingNumberAsync(string trackingNumber, int customerId, CancellationToken cancellationToken)
             => await repository.GetQuery<PackReturn>()
                .Where(p => p.TrackingNumber == trackingNumber && p.CustomerId == customerId)
                .Select(x => x.PackReturnId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<string> GetParcelReprintIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken)
            => await repository.GetQuery<Pack>()
                .Where(x => x.CustomerId == customerId && (x.PackNumber == packNumber || x.ParcelBarCode == packNumber))
                .Select(x => x.ParcelId)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<string> GetReturnParcelReprintIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken)
         => await repository.GetQuery<PackReturn>()
                .Where(x => x.CustomerId == customerId && x.PackNumber == packNumber).Select(x => x.ParcelId)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<Result> GetPackProductDetailAsync(string packNumber, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            // Get products in the pack
            List<PackDetailProducts> products = await repository.GetQuery<PackRetail>()
                .Where(pr => pr.CustomerId == customerId && pr.PackNumber == packNumber)
                .Join(repository.GetQuery<Product>(),
                    pr => new { pr.ProductCode, pr.CustomerId },
                    p => new { p.ProductCode, p.CustomerId }!,
                    (pr, p) => new PackDetailProducts
                    {
                        Code = p.ProductCode!,
                        Title = p.ProductName!,
                        Model = p.Model!,
                        Size = p.Size!,
                        Color = p.Color!,
                        Quantity = pr.Quantity
                    })
                .ToListAsync(cancellationToken);

            // Fetch the size (from Pack and PackageType)
            var packSizeData = await repository.GetQuery<Pack>()
                .Where(p => p.PackNumber == packNumber)
                .Join(repository.GetQuery<PackageType>(),
                    p => p.PackageTypeCode,
                    pt => pt.PackageTypeCode,
                    (p, pt) => new
                    {
                        Size = $"{pt.Width} x {pt.Length} x {pt.Height}"
                    })
                .FirstOrDefaultAsync(cancellationToken);

            //LocalizationLabelResult packDetailsLocalization = await localizationService.GetLocalizationByIdAsync(839, cancellationToken);
            //string localizedText = packDetailsLocalization?.Localization?.FirstOrDefault(l => l.LanguageId == languageId)?.Text ?? "Contenu du colis";
            //string title = localizedText + " : " + query.PackNumber + " - Taille : " + packSizeData?.Size;

            GetPackProductDetailResult result = new GetPackProductDetailResult
            {
                PackNumber = packNumber,
                Size = packSizeData?.Size,
                Product = products
            };

            return Result.Success(result);
        }

        public async Task<Pack> GetPackByIdAsync(int packId, CancellationToken cancellationToken = default)
        {
            Pack? pack = await repository.GetByIdAsync<Pack>(packId);
            if (pack == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PackNotFound, cancellationToken);
            }
            return pack;
        }

        public async Task<Pack> GetPackByIdAsync(int customerId, string orderNumber, int packId, CancellationToken cancellationToken = default)
        {
            Pack? pack = await repository.GetQuery<Pack>()
                .Where(x => x.PackId == packId && x.OrderNumber == orderNumber && x.CustomerId == customerId)
                .FirstOrDefaultAsync(cancellationToken);
            if (pack == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PackNotFound, cancellationToken);
            }
            return pack;
        }

        public async Task<List<Pack>> GetPacksByMasterPackIdAsync(int masterPackId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Pack>()
                .Where(x => x.MasterPackId == masterPackId)
                .ToListAsync(cancellationToken);
        }

        public async Task<Result> CreatePacksAsync(string orderNumber, string printerParcelFormat, List<XLFlowPackResult> packsListToCreate, CancellationToken cancellationToken)
        {
            bool packsToCreate = false;
            if (packsListToCreate != null) packsToCreate = true;
            string parcelFormat = !string.IsNullOrEmpty(printerParcelFormat) ? printerParcelFormat : "PDF";
            Guid customerGuid = userContext.CustomerGuid;

            CustomerCrossFlow? customerCrossFlow = await crossFlowRepository.GetQuery<CustomerCrossFlow>()
                .FirstOrDefaultAsync(c => c.CustomerId == customerGuid, cancellationToken);

            string orderId = orderNumber.Split('-')[0];
            XmlDocument? order = await crossPrestashopService.GetDataPrestashopAsync("orders/" + orderId, string.Empty, customerCrossFlow, cancellationToken);
            List<PackCmsResult> packCmsResults = new List<PackCmsResult>();

            XmlNodeList? orderRows = order?.SelectNodes("prestashop/order/associations/order_rows/order_row");

            foreach (XmlNode orderRow in orderRows)
            {
                if (orderRow.SelectSingleNode("id_order_carrier") == null)
                    continue;

                int packId = int.Parse(orderRow.SelectSingleNode("id_order_carrier")!.InnerText, CultureInfo.InvariantCulture);

                // Skip if this pack already exists
                if (packCmsResults.Any(x => x.PackId == packId))
                    continue;

                PackCmsResult packCmsResult = new PackCmsResult
                {
                    PackId = packId
                };

                // Select all rows with the same pack ID
                XmlNodeList? xmlNodeList = order?.SelectNodes(
                    $"prestashop/order/associations/order_rows/order_row[id_order_carrier='{packId}']"
                );

                List<PackRetailCmsResult> packRetailCmsResult = new List<PackRetailCmsResult>();

                if (xmlNodeList != null)
                {
                    foreach (XmlNode xmlNode in xmlNodeList)
                    {
                        string? productCode = xmlNode.SelectSingleNode("product_reference")?.InnerText;
                        if (string.IsNullOrEmpty(productCode))
                            continue;

                        ProductResult? product = await productService.GetProductByProductCodeAsync(productCode, userContext.CustomerId, cancellationToken);

                        PackRetailCmsResult retailEntity = new PackRetailCmsResult
                        {
                            ProductId = xmlNode.SelectSingleNode("product_id")?.InnerText ?? "",
                            ProductAttributeId = xmlNode.SelectSingleNode("product_attribute_id")?.InnerText ?? "",
                            ProductQuantity = int.Parse(xmlNode.SelectSingleNode("product_quantity")?.InnerText ?? "0", CultureInfo.InvariantCulture),
                            ProductName = xmlNode.SelectSingleNode("product_name")?.InnerText ?? "",
                            ProductReference = productCode,
                            ProductEan13 = xmlNode.SelectSingleNode("product_ean13")?.InnerText ?? "",
                            ProductPrice = xmlNode.SelectSingleNode("product_price")?.InnerText ?? "",
                            ProductUnitWeight = product?.Weight ?? 0
                        };

                        packRetailCmsResult.Add(retailEntity);
                    }
                }

                packCmsResult.Retails = packRetailCmsResult.ToList();
                packCmsResults.Add(packCmsResult);
            }

            List<XLFlowPackResult> xlFlowPackResults = new List<XLFlowPackResult>();

            foreach (PackCmsResult packCmsEntity in packCmsResults)
            {
                List<XLFlowPackResult.PackRetailResult> retails = new List<XLFlowPackResult.PackRetailResult>();
                decimal packWeight = 0;
                StringBuilder packageInfo1 = new StringBuilder();
                StringBuilder packageInfo2 = new StringBuilder();

                foreach (PackRetailCmsResult retailCms in packCmsEntity.Retails)
                {
                    XLFlowPackResult.PackRetailResult retail = new XLFlowPackResult.PackRetailResult
                    {
                        ProductCode = retailCms.ProductReference,
                        ProductQuantity = retailCms.ProductQuantity,
                        ProductUnitWeight = retailCms.ProductUnitWeight
                    };

                    retails.Add(retail);
                    packWeight += retail.ProductUnitWeight * retail.ProductQuantity;

                    packageInfo1.Append($"{retail.ProductCode}x{retail.ProductQuantity},");
                    packageInfo2.Append($"{retail.ProductCode}x{retail.ProductQuantity},");
                }

                XLFlowPackResult xlPack = new XLFlowPackResult
                {
                    Retails = retails,
                    Weight = packWeight,
                    PackageInformation1 = packageInfo1.ToString().TrimEnd(','),
                    PackageInformation2 = packageInfo2.ToString().TrimEnd(',')
                };

                if (!packsToCreate)
                {
                    xlFlowPackResults.Add(xlPack);
                    continue;
                }

                // Otherwise, only add if it's not a duplicate in packsListToCreate
                bool duplicateExists = packsListToCreate!.Any(existingPack =>
                    existingPack.Retails.Count == retails.Count &&
                    retails.All(retail =>
                        existingPack.Retails.Any(x =>
                            x.ProductCode == retail.ProductCode &&
                            x.ProductQuantity == retail.ProductQuantity)));

                if (!duplicateExists)
                    xlFlowPackResults.Add(xlPack);
            }

            if (xlFlowPackResults.Count > 0)
            {
                Result result = await ValidateAndCreatePacksAsync(orderNumber, xlFlowPackResults, parcelFormat, cancellationToken);
                return result;
            }
            return Result.Success();
        }

        private async Task<Result> ValidateAndCreatePacksAsync(string orderNumber, List<XLFlowPackResult> xlFlowPackResults, string parcelFormat, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            Order? order = await repository.GetQuery<Order>()
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && o.CustomerId == customerId, cancellationToken);

            if (order == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNumberUnknown, cancellationToken);

            if (order.StateCode != "101")
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidStatusForCreatePack, cancellationToken);

            List<OrderLine> orderLines = await repository.GetQuery<OrderLine>()
                .Where(ol => ol.OrderId == order.OrderId)
                .ToListAsync(cancellationToken);

            List<FinishParcelingResult> expeditionPackEntities = new List<FinishParcelingResult>();

            foreach (XLFlowPackResult xlPack in xlFlowPackResults)
            {
                FinishParcelingResult packResult = new FinishParcelingResult
                {
                    CarrierCode = order.CarrierCode ?? string.Empty,
                    CustomerId = customerId,
                    OrderNumber = orderNumber,
                    Login = login,
                    PackageTypeLabel = "NUL",
                    WeightEstablished = xlPack.Weight,
                    PackageInformation1 = xlPack.PackageInformation1,
                    PackageInformation2 = xlPack.PackageInformation2,
                    Amount = 0
                };

                if (xlPack.Retails != null)
                {
                    foreach (XLFlowPackResult.PackRetailResult retail in xlPack.Retails)
                    {
                        if (string.IsNullOrWhiteSpace(retail.ProductCode))
                            continue;

                        OrderLine? orderLine = orderLines.FirstOrDefault(ol => ol.ProductCode == retail.ProductCode);
                        if (orderLine == null)
                        {
                            Dictionary<string, string> errorParams = new Dictionary<string, string>
                                {
                                    { "{productCode}", retail.ProductCode }
                                };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductMissing, errorParams, cancellationToken);
                        }

                        packResult.PackRetailEntities.Add(new PackRetailEntity
                        {
                            ProductCode = retail.ProductCode,
                            Quantity = retail.ProductQuantity,
                            CustomsNomenclature = retail.ProductCustomsNomenclature,
                            OriginCountry = retail.ProductOriginCountry,
                            UnitWeight = retail.ProductUnitWeight,
                            OrderLineNumber = orderLine.SequentialNumber
                        });
                    }
                }

                expeditionPackEntities.Add(packResult);
            }

            string token = await authService.GetWarehouseAuthTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidToken, cancellationToken);

            FinishParcelingCommand command = new FinishParcelingCommand()
            {
                CustomerId = customerId,
                CrossDesk360User = login,
                PrinterParcelFormat = parcelFormat,
                PackEntities = expeditionPackEntities.ToArray(),
                ProductEntities = Array.Empty<ParcelProductResult>(),
                OrderNature = order.OrderNature?.ToString() ?? string.Empty,
                Zone = string.Empty,
                CurrentBurstGlobalId = -1,
                Identificant = orderNumber,
                PrinterParcelName = string.Empty,
                PrinterDocumentName = string.Empty,
                PrinterA4Name = string.Empty,
                PrinterSpecialName = string.Empty,
                PackNumber = string.Empty
            };

            Domain.Results.PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterParcelName, cancellationToken);
            command.PrinterUrl = printer?.Url ?? string.Empty;
            command.CrossDesk360User = login;
            return await parcelingService.FinishParcelingAsync(command, token, cancellationToken);
        }
    }
}
