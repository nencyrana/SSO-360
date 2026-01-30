#region Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.AddComment;
using Crosslog.Crossdesk360.Application.Features.Order.AddOrderLine;
using Crosslog.Crossdesk360.Application.Features.Order.AddSerial;
using Crosslog.Crossdesk360.Application.Features.Order.CancelOrder;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPack;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPacks;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.DeleteSerial;
using Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel;
using Crosslog.Crossdesk360.Application.Features.Order.GetAvailableProductLots;
using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocument;
using Crosslog.Crossdesk360.Application.Features.Order.GetDocumentById;
using Crosslog.Crossdesk360.Application.Features.Order.GetLinkedOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetLogisticProcedures;
using Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderDocumentPdf;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderEvents;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetParameter;
using Crosslog.Crossdesk360.Application.Features.Order.GetSerials;
using Crosslog.Crossdesk360.Application.Features.Order.PrintSingleDocument;
using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Application.Features.Order.Resend;
using Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.ValidateProductLots;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class OrderService(
        IGlobalCustomerRepository repository,
        IQuickAccessService quickAccessService,
        IReturnService returnService,
        IToolsService toolsService,
        IMessageService messageService,
        IProductService productService,
        IGlobalCustomerService globalCustomerService,
        ISoapRequestService soapRequestService,
        IPrinterService printerService,
        IUserContext userContext,
        IConfiguration configuration,
        IStockSupportService stockSupportService,
        IExpeditionService expeditionService,
        IOrderSharedService orderSharedService,
        ICustomExceptionService customExceptionService,
        IMailService mailService,
        ICarrierPlateformRepository carrierPlateformRepository,
        IOrderNatureService orderNatureService,
        IOrderCarrierService orderCarrierService,
        IPackService packService,
        IOrderBoxService orderBoxService,
        ICustomerParameterService customerParameterService,
        IWsShippingCalendarExternalApiService wsShippingCalendarExternalApiService,
        IBrandService brandService,
        ITaxService taxService) : IOrderService
    {
        #region GetOrdersAsync
        public async Task<List<GetOrdersResult>> GetOrdersAsync(GetOrdersQuery query,
                        CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            List<string> roles = userContext.UserRoles;

            UserInfoResult? authenticationUser = await globalCustomerService.GetCurrentUserAsync(cancellationToken);

            OrderHelper.ApplyRoleBasedQueryAdjustments(query, roles, authenticationUser);

            query.PartialOrder = await IsPartialExpeditionAuthorizedAsync(customerId, cancellationToken);

            var builder = new GetOrderSqlQueryBuilder(query, customerId);
            var sqlQuery = builder.BuildQuery();

            var resultQuery = await repository
                .GetSqlQuery<OrderEFQueryResult>(
                    sqlQuery,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("Limit", query.Limit))
                .ToListAsync(cancellationToken);

            return resultQuery.Adapt<List<GetOrdersResult>>();
        }
        #endregion

        #region GetCustomerOrderAsync
        public async Task<GetOrdersResult> GetCustomerOrderAsync(GetByOrderNumberQuery query,
                                CancellationToken ctx = default)
        {
            var customerOrder = await orderSharedService.GetOrderRetailAsync(query, ctx);

            if (customerOrder is null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, ctx);
            }

            if (!string.IsNullOrEmpty(customerOrder.BillingAttribute?.DdpFlag))
            {
                customerOrder.BillingAttribute.DdpFlag =
                    await orderCarrierService.GetIncotermInternalAsync(customerOrder, ctx)
                    ?? string.Empty;
            }

            return customerOrder;
        }
        #endregion

        #region GetDocumentAsync
        public async Task<Result> GetDocumentAsync(GetDocumentQuery query,
            CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            List<DocumentGridResult> documents = await repository.GetQuery<OrderDocument>()
                .AsNoTracking()
                 .Where(doc => doc.CustomerId == customerId &&
                               doc.OrderNumber == query.OrderNumber &&
                               doc.DocumentType != AppConsts.OrderConsts.CARRIER_LABEL)
                 .Select(doc => new DocumentGridResult
                 {
                     DocumentId = Guid.Parse(doc.DocumentId),
                     Type = doc.DocumentType.ToUpper(CultureInfo.InvariantCulture),
                     Copies = doc.Copies,
                     TemporaryPackId = doc.TemporaryPackId != null ? doc.TemporaryPackId.ToString() : string.Empty
                 })
                 .ToListAsync(cancellationToken: ctx);

            return Result.Success(documents);
        }
        #endregion

        #region GetParameterAsync
        public async Task<Result> GetParameterAsync(GetParameterQuery query,
            CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;

            List<ParameterResult> parameters = await repository.GetQuery<OrderParameter>()
                .AsNoTracking()
                .Where(p => p.CustomerId == customerId &&
                            p.OrderNumber == query.OrderNumber)
                .Select(p => new ParameterResult
                {
                    Key = p.ParameterName!,
                    Value = p.ParameterValue!
                })
                .ToListAsync(cancellationToken: ctx);

            return Result.Success(parameters);
        }
        #endregion

        #region GetOrderLitigesAsync
        public async Task<List<LitigeResult>> GetOrderLitigesAsync(string orderNumber,
            CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                userContext.CustomerId,
                OrderNumber = orderNumber
            };

            List<LitigeResult> result = await repository.GetSqlQuery<LitigeResult>(OrderQueries.SQL_ORDER_LITIGE_GET,
                                            new MySqlParameter("CustomerId", parameters.CustomerId),
                                            new MySqlParameter("OrderNumber", parameters.OrderNumber))
                                        .AsNoTracking()
                                        .ToListAsync(cancellationToken);
            return result;
        }
        #endregion

        #region GetLinkedOrdersAsync
        public async Task<List<GetOrdersResult>> GetLinkedOrdersAsync(GetLinkedOrdersQuery query, CancellationToken cancellationToken = default)
        {
            var parameters = new
            {
                userContext.CustomerId,
                query.OrderNumberMother,
                query.OrderNumber
            };

            List<LinkedOrderEFQueryResult> result = await repository.GetSqlQuery<LinkedOrderEFQueryResult>(OrderQueries.SQL_LINKED_ORDERS_GET,
                new MySqlParameter("CustomerId", parameters.CustomerId),
                new MySqlParameter("OrderNumberMother", parameters.OrderNumberMother),
                new MySqlParameter("OrderNumber", parameters.OrderNumber)).AsNoTracking().ToListAsync(cancellationToken);

            List<GetOrdersResult> customerOrderEntities = result
                                        .Adapt<List<GetOrdersResult>>()
                                        .Select(item =>
                                        {
                                            LinkedOrderEFQueryResult deliveryAddress = result.First(x => x.OrderId == item.OrderId);
                                            item.DeliveryAddress = new DeliveryAddressResult
                                            {
                                                LastName = deliveryAddress.LastName,
                                                ZipCode = deliveryAddress.ZipCode,
                                                City = deliveryAddress.City,
                                                Country = deliveryAddress.Country
                                            };
                                            return item;
                                        })
                                        .ToList();

            return customerOrderEntities;
        }
        #endregion

        #region GetLogisticProceduresAsync
        public async Task<List<LogisticProcedureResult>> GetLogisticProceduresAsync(GetLogisticProceduresQuery query, CancellationToken cancellationToken = default)
        {
            List<LogisticProcedureResult> logisticProcedures = await repository.GetSqlQuery<LogisticProcedureResult>(OrderQueries.SQL_LOGISTIC_PROCEDURES_GET,
                new MySqlParameter("CustomerId", userContext.CustomerId),
                new MySqlParameter("OrderNumber", query.OrderNumber)).AsNoTracking().ToListAsync(cancellationToken);

            return logisticProcedures;
        }
        #endregion

        #region CreateOrderAsync
        public async Task<bool> CreateOrderAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string entitySerialized = JsonSerializer.Serialize(command);
            try
            {
                return await repository.ExecuteInTransactionAsync(async () =>
                {
                    bool stockManagment = await customerParameterService.IsModeGestionStockAsync(customerId, cancellationToken);

                    if (!string.IsNullOrEmpty(command.OrderGroupId))
                    {
                        int state = await GetOrderGroupStateAsync(customerId,
                            command.OrderGroupId,
                            cancellationToken);

                        if (state == -1)
                        {
                            await CreateOrderGroupAsync(customerId, command.OrderGroupId, cancellationToken);
                        }
                        else if (state > 0)
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ErrorAddOrderCurrentGroup, cancellationToken);
                        }
                        command.OrderGroupId = (await GetOrderGroupIdAsync(customerId,
                            command.OrderGroupId,
                            cancellationToken)).ToString(CultureInfo.InvariantCulture);
                    }
                    await CreateCustomerOrderAsync(customerId, command, userName, false, stockManagment, cancellationToken);
                    await CreateLogAsync(customerId, 0, 0, command.OrderNumber, 0, "", entitySerialized, userName, cancellationToken);
                    return true;
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                await CreateLogAsync(customerId, 0, 0, command.OrderNumber, 0, "", entitySerialized, userName, cancellationToken);
                throw ex;
            }
        }
        #endregion

        #region GetOrderGroupStateAsync
        public async Task<int> GetOrderGroupStateAsync(int customerId, string orderGroupName, CancellationToken cancellationToken = default)
            => await repository
                        .GetQuery<OrderGroup>()
                        .AsNoTracking()
                        .Where(x => x.CustomerId == customerId && x.Name == orderGroupName)
                        .Select(x => (int?)x.State)
                        .FirstOrDefaultAsync(cancellationToken) ?? -1;
        #endregion

        #region CreateOrderGroupAsync
        public async Task CreateOrderGroupAsync(int customerId, string orderGroupName, CancellationToken cancellationToken = default)
        {
            OrderGroup orderGroup = new()
            {
                CustomerId = customerId,
                Name = orderGroupName,
                CreatedDate = DateTime.Now,
            };

            await repository.AddAsync(orderGroup, cancellationToken: cancellationToken);
        }
        #endregion

        #region GetOrderGroupIdAsync
        public async Task<int> GetOrderGroupIdAsync(int customerId, string orderGroupName, CancellationToken cancellationToken = default)
            => await repository.GetQuery<OrderGroup>()
                                .Where(x => x.CustomerId == customerId && x.Name == orderGroupName).Select(x => (int?)x.OrderGroupId)
                                .FirstOrDefaultAsync(cancellationToken) ?? -1;
        #endregion

        #region CreateCustomerOrderAsync
        public async Task<Result> CreateCustomerOrderAsync(int customerId, CreateOrderCommand customerOrder, string login, bool csvOrderType, bool stockManagment, CancellationToken cancellationToken)
        {
            var user = await globalCustomerService.GetCurrentUserAsync(cancellationToken);

            customerOrder.AuthenticationUserId = user.AuthenticationUserId;
            if (!string.IsNullOrEmpty(customerOrder?.DeliveryAddress.Comments))
            {
                customerOrder.DeliveryAddress.Comments = Regex.Replace(customerOrder.DeliveryAddress.Comments, @"\p{Cs}", "");
            }
            await PrepareOrderAsync(customerId, customerOrder!, csvOrderType, stockManagment, true, true, cancellationToken);

            customerOrder!.DeliveryAddress.DeliveryAddressId = await CreateDeliveryAddressAsync(customerOrder);
            customerOrder.BillingAddress.BillingAddressId = await CreateInvoiceAddressAsync(customerOrder);

            if (await ExistCustomerOrderAsync(customerId, customerOrder.OrderNumber, true, cancellationToken))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderALreadyExsists, cancellationToken));
            }

            await CreateOrderDbAsync(customerOrder);

            customerOrder.OrderId = await GetOrderIdByNumberAsync(customerOrder.CustomerId, customerOrder.OrderNumber, cancellationToken);

            await CreateOrRecoverTokenAuthIfPlanningBlockedAsync(customerId, customerOrder, cancellationToken);

            if (customerOrder.Expeditor != null &&
                (!string.IsNullOrEmpty(customerOrder.Expeditor.LastName) ||
                 !string.IsNullOrEmpty(customerOrder.Expeditor.Name) ||
                 !string.IsNullOrEmpty(customerOrder.Expeditor.CompagnyName)))
            {
                OrderExpeditor? existingExpeditor = await repository
                    .GetQuery<OrderExpeditor>()
                    .FirstOrDefaultAsync(x => x.OrderId == customerOrder.OrderId, cancellationToken);

                if (existingExpeditor != null)
                {
                    await repository.DeleteAsync<OrderExpeditor>(existingExpeditor.OrderId, cancellationToken: cancellationToken);
                }

                OrderExpeditor newExpeditor = new OrderExpeditor
                {
                    OrderId = customerOrder.OrderId,
                    Address = customerOrder.Expeditor.Address,
                    Address2 = customerOrder.Expeditor.Address2,
                    Address3 = customerOrder.Expeditor.Address3,
                    City = customerOrder.Expeditor.City,
                    CompagnyName = customerOrder.Expeditor.CompagnyName,
                    Country = customerOrder.Expeditor.Country,
                    LastName = customerOrder.Expeditor.LastName,
                    Name = customerOrder.Expeditor.Name,
                    PhoneNumber = customerOrder.Expeditor.PhoneNumber,
                    Province = customerOrder.Expeditor.Province,
                    ZipCode = customerOrder.Expeditor.ZipCode,
                    Type = customerOrder.Expeditor.Type
                };

                await repository.AddAsync(newExpeditor, cancellationToken: cancellationToken);
            }
            customerOrder.Parameters = customerOrder.Parameters?
                    .Where(x => x.Key != "shippingCalendar_url" && x.Key != "tracking_url_code")
                    .ToList();
            await CreateOrderParametersAsync(customerId, customerOrder, cancellationToken);

            //if (customerOrder.Lines == null || !customerOrder.Lines.Any())
            //    return Result.Failure();

            List<string> duplicateCodes = customerOrder.Lines
                .GroupBy(x => x.Code.Trim())
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateCodes.Count > 0)
            {
                Error error = await messageService.GetErrorMessage(ClientErrors.DuplicateProductCommad, cancellationToken);
                string errString = error.Description;
                errString.Replace("[0]", duplicateCodes[0]).Replace("[1]", customerOrder.OrderNumber);

                return Result.Failure(new Error(error.Code, errString, error.Status));
            }

            if (customerOrder.Lines != null)
            {
                foreach (OrderLineResult line in customerOrder.Lines)
                {
                    OrderLine orderLine = new OrderLine
                    {
                        CustomerId = customerOrder.CustomerId,
                        OrderNumber = customerOrder.OrderNumber,
                        OrderId = customerOrder.OrderId,
                        ProductId = line.ProductId,
                        ProductCode = line.Code.Trim(),
                        Quantity = line.Quantity,
                        InitialQuantity = line.InitialQuantity,
                        CurrentQuantity = line.ReservedQuantity,
                        BundleQuantity = line.BundleQuantity,
                        ProductName = line.Label,
                        UnitPriceTTC = line.UnitPriceTTC,
                        UnitPriceHT = line.UnitPriceHT,
                        DiscountedUnitPriceTTC = line.DiscountedUnitPriceTTC,
                        DiscountedUnitPriceHT = line.DiscountedUnitPriceHT,
                        CodeTVA = line.CodeTVA,
                        OrderNumberMother = customerOrder.OrderNumberMother,
                        WeeeAmount = line.WeeeAmount,
                        Preparation = line.Preparation,
                        BoxPreparation = line.BoxPreparation,
                        Instruction = line.Instruction,
                        CustomsNomenclature = line.CustomsNomenclature,
                        OriginCountry = line.OriginCountry,
                        UnitWeight = line.UnitWeight,
                        SequentialNumber = line.SequentialNumber,
                        TaxRate = line.TvaRate
                    };

                    await repository.AddAsync(orderLine, cancellationToken: cancellationToken);
                    int orderLineId = orderLine.OrderLineId;

                    if (line.OrderlineComplements != null)
                    {
                        foreach (OrderLineComplement complement in line.OrderlineComplements)
                        {
                            complement.OrderLineId = orderLineId;
                            await repository.AddAsync(complement, cancellationToken: cancellationToken);
                        }
                    }

                    if (line.OrderLineLotResult != null)
                    {
                        List<OrderLineLot> lots = line.OrderLineLotResult
                            .Where(x => x.Quantity > 0)
                            .Select(lot => new OrderLineLot
                            {
                                OrderlineId = orderLineId,
                                ProductLotId = lot.ProductLotId,
                                Quantity = lot.Quantity
                            }).ToList();

                        await repository.AddRangeAsync(lots, cancellationToken: cancellationToken);
                    }

                }
            }
            Result privateTrackingResult = await quickAccessService.WsTrackingCreateTrackingPageShortLinkAsync(customerOrder.OrderNumber, customerId, cancellationToken);
            if (privateTrackingResult.IsSuccess && privateTrackingResult.Data is string trackingUrlCode && !string.IsNullOrEmpty(trackingUrlCode))
            {
                await CreateOrderParameterAsync(customerId, customerOrder.OrderNumber, "1", "tracking_url_code", trackingUrlCode);
            }

            await repository.GetQuery<OrderLogisticProcedure>()
                    .Where(x => x.OrderId == customerOrder.OrderId)
                    .ExecuteDeleteAsync(cancellationToken);

            //await repository.RemoveRangeAsync(existingOrderLogisticProcedure, cancellationToken: cancellationToken);

            if (customerOrder.LogisticProcedures?.Count > 0)
            {
                List<string> logisticProcedureCodes = customerOrder.LogisticProcedures.Select(x => x.Code).ToList();

                List<LogisticProcedure> logisticProcedures = await repository.GetQuery<LogisticProcedure>()
                    .Where(x => logisticProcedureCodes.Contains(x.Code) && x.CustomerId == customerId)
                    .ToListAsync(cancellationToken: cancellationToken);


                List<OrderLogisticProcedure> orderLogisticProcedures = logisticProcedures.Select(lp => new OrderLogisticProcedure
                {
                    OrderId = customerOrder.OrderId,
                    LogisticProcedureId = lp.LogisticProcedureId
                }).ToList();

                await repository.AddRangeAsync(orderLogisticProcedures, cancellationToken: cancellationToken);
            }
            return Result.Success();

        }
        #endregion

        #region CreateOrderParameterAsync
        private async Task CreateOrderParameterAsync(int customerId, string orderNumber, string parameterGroup, string parameterName, string parameterValue)
        {
            OrderParameter orderParameter = new OrderParameter
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                ParameterGroup = parameterGroup,
                ParameterName = parameterName,
                ParameterValue = parameterValue
            };

            await repository.AddAsync(orderParameter);
        }
        #endregion

        #region ValidateDeliveryAddressAsync
        private async Task ValidateDeliveryAddressAsync(CreateOrderCommand customerOrder,
            bool forbiddenCharacter, CancellationToken cancellationToken)
        {
            var tasks = new[]
            {
                ValidateAddressAsync(customerOrder.DeliveryAddress.FirstName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.LastName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.CorporateName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.Address1, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.Address2, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.Address3, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.DeliveryAddress.City, forbiddenCharacter, cancellationToken)
            };

            var results = await Task.WhenAll(tasks);

            customerOrder.DeliveryAddress.FirstName = results[0];
            customerOrder.DeliveryAddress.LastName = results[1];
            customerOrder.DeliveryAddress.CorporateName = results[2];
            customerOrder.DeliveryAddress.Address1 = results[3];
            customerOrder.DeliveryAddress.Address2 = results[4];
            customerOrder.DeliveryAddress.Address3 = results[5];
            customerOrder.DeliveryAddress.City = results[6];

            if (!string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.PickupPointNumber))
            {
                customerOrder.DeliveryAddress.PickupPointNumber = customerOrder.DeliveryAddress.PickupPointNumber.Trim();
            }

            if (!string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.Country))
            {
                customerOrder.DeliveryAddress.Country = customerOrder.DeliveryAddress.Country.ToUpperInvariant();
            }
        }
        #endregion

        #region ValidateBillingAddressAsync
        private async Task ValidateBillingAddressAsync(CreateOrderCommand customerOrder,
            bool forbiddenCharacter, CancellationToken cancellationToken)
        {
            var tasks = new[]
            {
                ValidateAddressAsync(customerOrder.BillingAddress.FirstName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.LastName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.CorporateName, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.Address1, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.Address2, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.Address3, forbiddenCharacter, cancellationToken),
                ValidateAddressAsync(customerOrder.BillingAddress.City, forbiddenCharacter, cancellationToken)
            };

            var results = await Task.WhenAll(tasks);

            customerOrder.BillingAddress.FirstName = results[0];
            customerOrder.BillingAddress.LastName = results[1];
            customerOrder.BillingAddress.CorporateName = results[2];
            customerOrder.BillingAddress.Address1 = results[3];
            customerOrder.BillingAddress.Address2 = results[4];
            customerOrder.BillingAddress.Address3 = results[5];
            customerOrder.BillingAddress.City = results[6];

            if (!string.IsNullOrWhiteSpace(customerOrder.BillingAddress.Country))
            {
                customerOrder.BillingAddress.Country = customerOrder.BillingAddress.Country.ToUpperInvariant();
            }

            // Validate Expeditor (if exists)
            if (customerOrder.Expeditor?.Country != null && !string.IsNullOrWhiteSpace(customerOrder.Expeditor.Country))
            {
                customerOrder.Expeditor.Country = customerOrder.Expeditor.Country.ToUpperInvariant();
            }
        }
        #endregion

        #region CleanDeliveryPhoneNumbersAsync
        private async Task CleanDeliveryPhoneNumbersAsync(CreateOrderCommand customerOrder, bool formatPhone, CancellationToken cancellationToken)
        {
            var country = customerOrder.DeliveryAddress.Country;

            var tasks = new[]
            {
                CleanPhoneNumberAsync(formatPhone, customerOrder.DeliveryAddress.MobilePhone, country, cancellationToken),
                CleanPhoneNumberAsync(formatPhone, customerOrder.DeliveryAddress.Phone1, country, cancellationToken),
                CleanPhoneNumberAsync(formatPhone, customerOrder.DeliveryAddress.Phone2, country, cancellationToken),
                CleanPhoneNumberAsync(formatPhone, customerOrder.DeliveryAddress.Phone3, country, cancellationToken)
            };

            var results = await Task.WhenAll(tasks);

            customerOrder.DeliveryAddress.MobilePhone = results[0];
            customerOrder.DeliveryAddress.Phone1 = results[1];
            customerOrder.DeliveryAddress.Phone2 = results[2];
            customerOrder.DeliveryAddress.Phone3 = results[3];

            string phone1 = string.Empty;

            if (customerOrder.DeliveryAddress.Country == "FR" && !customerOrder.DeliveryAddress.MobilePhone.StartsWith("06", StringComparison.Ordinal) && !customerOrder.DeliveryAddress.MobilePhone.StartsWith("07", StringComparison.Ordinal))
            {
                if (!string.IsNullOrEmpty(customerOrder.DeliveryAddress.MobilePhone))
                {
                    phone1 = customerOrder.DeliveryAddress.MobilePhone;
                    customerOrder.DeliveryAddress.MobilePhone = string.Empty;
                }

                if (customerOrder.DeliveryAddress.Phone1.StartsWith("06", StringComparison.Ordinal) || customerOrder.DeliveryAddress.Phone1.StartsWith("07", StringComparison.Ordinal))
                {
                    customerOrder.DeliveryAddress.MobilePhone = customerOrder.DeliveryAddress.Phone1;
                    customerOrder.DeliveryAddress.Phone1 = string.Empty;
                }
                else if (customerOrder.DeliveryAddress.Phone2.StartsWith("06", StringComparison.Ordinal) || customerOrder.DeliveryAddress.Phone2.StartsWith("07", StringComparison.Ordinal))
                {
                    customerOrder.DeliveryAddress.MobilePhone = customerOrder.DeliveryAddress.Phone2;
                    customerOrder.DeliveryAddress.Phone2 = string.Empty;
                }
                else if (customerOrder.DeliveryAddress.Phone3.StartsWith("06", StringComparison.Ordinal) || customerOrder.DeliveryAddress.Phone3.StartsWith("07", StringComparison.Ordinal))
                {
                    customerOrder.DeliveryAddress.MobilePhone = customerOrder.DeliveryAddress.Phone3;
                    customerOrder.DeliveryAddress.Phone3 = string.Empty;
                }
            }

            if (!string.IsNullOrEmpty(phone1))
            {
                customerOrder.DeliveryAddress.Phone1 = phone1;
            }
        }
        #endregion

        #region PrepareOrderAsync
        private async Task<Result> PrepareOrderAsync(int customerId,
            CreateOrderCommand customerOrder,
            bool csvOrderType,
            bool stockManagment,
            bool userInterface,
            bool newOrder,
            CancellationToken cancellationToken)
        {
            await productService.ValidateIdentifiantAsync(customerOrder.OrderNumber);
            if (customerOrder.Lines != null)
            {
                foreach (OrderLineResult line in customerOrder.Lines)
                {
                    line.InitialQuantity = line.Quantity;
                    line.OriginalQuantity = line.Quantity;
                    line.OriginalBundleQuantity = line.BundleQuantity;
                }
            }

            // Validate Delivery Address
            bool forbiddenCharacter = await globalCustomerService.GetParameterValueAsync(customerId,
                        "forbidden_characters",
                        cancellationToken) == "1";

            await ValidateDeliveryAddressAsync(customerOrder, forbiddenCharacter, cancellationToken);

            // Validate Billing Address
            await ValidateBillingAddressAsync(customerOrder, forbiddenCharacter, cancellationToken);

            if (string.IsNullOrWhiteSpace(customerOrder.OrderNumber))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNumberRequired, cancellationToken);
            }

            if (string.IsNullOrWhiteSpace(customerOrder.CarrierCode))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CarrierChoiceRequired, cancellationToken));
            }

            if (string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.LastName) &&
                string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.CorporateName))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CompanyNameRequired, cancellationToken));
            }

            if (string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.Address1))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.AddressRequired, cancellationToken));
            }

            if (string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.City))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CityRequired, cancellationToken));
            }

            if (string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.Country))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CountryRequired, cancellationToken));
            }

            CustomerInfoResult? currentCustomer = await globalCustomerService.GetCustomerByIdAsync(userContext.CustomerId, cancellationToken);
            if (currentCustomer?.Monitoring == 1)
            {
                customerOrder.MonitorState = 0;
            }

            if (customerOrder.OrderDate == null || customerOrder.OrderDate == DateTime.MinValue)
            {
                customerOrder.OrderDate = DateTime.Now;
            }

            int? brandId = await brandService.GetBrandIdByCodeAsync(customerId, customerOrder.BrandCode, cancellationToken);

            BrandResult? brandEntityParameter = null;

            if (customerOrder.Parameters != null)
            {
                foreach (ParameterResult parameterEntity in customerOrder.Parameters)
                {
                    brandEntityParameter = await brandService.GetBrandByParameterAsync(
                        parameterEntity.Key,
                        parameterEntity.Value,
                        customerId,
                        brandId ?? 0,
                        cancellationToken
                    );

                    if (brandEntityParameter != null)
                    {
                        customerOrder.BrandId = brandEntityParameter.BrandId;
                        customerOrder.BrandCode = brandEntityParameter.Code;
                        break;
                    }
                }
            }
            if (!string.IsNullOrEmpty(customerOrder.DocumentUrl))
            {
                int totalExecutions = 1;

                if (customerOrder.IsDocumentUrlInvoice == "1")
                {
                    int isEuropeanCountry = await IsEuropeanCountryCodeAsync(customerOrder.DeliveryAddress.Country
                        , cancellationToken);
                    if (isEuropeanCountry == 0)
                    {
                        totalExecutions = 5;
                    }
                }

                List<ParameterResult> parameterList = customerOrder.Parameters?.ToList() ?? [];

                IEnumerable<ParameterResult> newParameters = Enumerable.Repeat(new ParameterResult
                {
                    Key = "print_document",
                    Value = customerOrder.DocumentUrl,
                    Group = "1"
                }, totalExecutions);

                parameterList.AddRange(newParameters);

                customerOrder.Parameters = parameterList.ToList();
            }

            UserInfoResult user = await globalCustomerService.GetCurrentUserAsync(cancellationToken);
            if (!string.IsNullOrEmpty(user?.Brand))
            {
                customerOrder.BrandCode = user.Brand;
            }
            else if (string.IsNullOrWhiteSpace(customerOrder.BrandCode))
            {
                string? brandCode = (await brandService.GetBrandListCacheAsync(cancellationToken))
                                    .FirstOrDefault()?.Code;

                if (brandCode is not null)
                {
                    customerOrder.BrandCode = brandCode;
                }
            }

            bool formatPhone = await globalCustomerService.GetParameterValueAsync(customerId,
                AppConsts.OrderConsts.FORMAT_PHONE_NUMBER,
                cancellationToken) == "1";

            await CleanDeliveryPhoneNumbersAsync(customerOrder, formatPhone, cancellationToken);

            if (!string.IsNullOrEmpty(customerOrder.DeliveryAddress.Email) && await globalCustomerService.GetParameterValueAsync(customerId, "control_email", cancellationToken) == "1")
            {
                if (!Regex.IsMatch(customerOrder.DeliveryAddress.Email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.EmailIncorrect, cancellationToken);
                }
            }

            Country? deliveryCountry = await GetCountryInformationAsync(customerOrder.DeliveryAddress.Country, cancellationToken);

            if (deliveryCountry == null)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CountryDeliveryCodeIncorrect, cancellationToken));
            }

            if (customerOrder.DeliveryAddress.ZipCode == null)
            {
                customerOrder.DeliveryAddress.ZipCode = string.Empty;
            }
            string[] replacements = new[] { " ", "-", "." };
            string zipCodeNormalize = replacements.Aggregate(customerOrder.DeliveryAddress.ZipCode, (current, r) => current.Replace(r, string.Empty));

            string countryCode = deliveryCountry.Code.ToUpperInvariant();
            if (countryCode == "LU")
                zipCodeNormalize = zipCodeNormalize.Replace("L", string.Empty, StringComparison.Ordinal);
            if (countryCode == "LT")
                zipCodeNormalize = zipCodeNormalize.Replace("LT", string.Empty, StringComparison.Ordinal);
            if (countryCode == "LV")
                zipCodeNormalize = zipCodeNormalize.Replace("LV", string.Empty, StringComparison.Ordinal);

            if (deliveryCountry.ZipCodeCompareCharCount.HasValue && zipCodeNormalize.Length > deliveryCountry.ZipCodeCompareCharCount.Value)
                zipCodeNormalize = zipCodeNormalize.Substring(0, deliveryCountry.ZipCodeCompareCharCount.Value);

            customerOrder.DeliveryAddress.ZipCode = zipCodeNormalize;
            if (deliveryCountry.ZipCodeVerification > 0 && string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.ZipCode))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.ZipCodeRequired, cancellationToken));
            }

            if ((deliveryCountry.ZipCodeVerification == 2 || deliveryCountry.ZipCodeVerification == 4) &&
                !string.IsNullOrEmpty(deliveryCountry.RegExpZipCode))
            {
                Regex regex = new Regex(deliveryCountry.RegExpZipCode, RegexOptions.IgnoreCase);
                if (!regex.IsMatch(customerOrder.DeliveryAddress.ZipCode))
                {
                    return Result.Failure(await messageService.GetErrorMessage(ClientErrors.PostalCodeFormatIncorrect, cancellationToken));
                }
            }
            if ((deliveryCountry.ZipCodeVerification == 3 || deliveryCountry.ZipCodeVerification == 4) &&
               !customerOrder.DeliveryAddress.City.Contains("CEDEX", StringComparison.OrdinalIgnoreCase) &&
               !await IsValidZipCodeAsync(deliveryCountry.CountryId, zipCodeNormalize))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.PostalCodeIncorrectForCountry, cancellationToken));
            }
            if (deliveryCountry.ZipCodeVerification == 0)
            {
                customerOrder.DeliveryAddress.ZipCode = string.Empty;
            }
            if (deliveryCountry.ProvinceVerification == 1 && string.IsNullOrEmpty(await GetProvinceCodeAsync(deliveryCountry.CountryId,
                customerOrder.DeliveryAddress.Province,
                cancellationToken)))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.ProvinceIncorrect, cancellationToken));
            }
            else if (deliveryCountry.ProvinceVerification == 2 && !string.IsNullOrEmpty(customerOrder.DeliveryAddress.Province) &&
                    string.IsNullOrEmpty(await GetProvinceCodeAsync(deliveryCountry.CountryId, customerOrder.DeliveryAddress.Province, cancellationToken)))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.ProvinceIncorrect, cancellationToken));
            }
            else
            {
                customerOrder.DeliveryAddress.Province = string.Empty;
            }

            if (string.IsNullOrEmpty(customerOrder.BillingAddress.LastName) && string.IsNullOrEmpty(customerOrder.BillingAddress.CorporateName))
            {
                customerOrder.BillingAddress.FirstName = customerOrder.DeliveryAddress.FirstName;
                customerOrder.BillingAddress.LastName = customerOrder.DeliveryAddress.LastName;
                customerOrder.BillingAddress.Address1 = customerOrder.DeliveryAddress.Address1;
                customerOrder.BillingAddress.Address2 = customerOrder.DeliveryAddress.Address2;
                customerOrder.BillingAddress.Address3 = customerOrder.DeliveryAddress.Address3;
                customerOrder.BillingAddress.ZipCode = customerOrder.DeliveryAddress.ZipCode;
                customerOrder.BillingAddress.CorporateName = customerOrder.DeliveryAddress.CorporateName;
                customerOrder.BillingAddress.City = customerOrder.DeliveryAddress.City;
                customerOrder.BillingAddress.Email = customerOrder.DeliveryAddress.Email;
                customerOrder.BillingAddress.Phone1 = customerOrder.DeliveryAddress.MobilePhone;
                customerOrder.BillingAddress.MobilePhone = customerOrder.DeliveryAddress.MobilePhone;
                customerOrder.BillingAddress.Country = customerOrder.DeliveryAddress.Country;
                customerOrder.BillingAddress.Province = customerOrder.DeliveryAddress.Province;
            }
            Country? billingCountry = await GetCountryInformationAsync(customerOrder.BillingAddress.Country, cancellationToken);
            if (billingCountry == null)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.BillingCountryCodeIncorrect, cancellationToken));
            }
            if (customerOrder.FinalCustomerNumber == null)
            {
                customerOrder.FinalCustomerNumber = string.Empty;
            }
            string carrierCode = customerOrder.CarrierCode;

            decimal productsWeight = 0;
            bool alertInternationalPrice = false;

            bool europeanCountry = await IsEuropeanCountryCodeAsync(customerOrder.DeliveryAddress.Country, cancellationToken) == 1;
            if (!europeanCountry)
            {
                if (!csvOrderType)
                {
                    if (customerOrder.Lines == null || customerOrder.Lines.Count == 0)
                    {
                        if (await globalCustomerService.GetParameterValueAsync(customerId,
                            AppConsts.OrderConsts.DESACTIVATION_FACTURATION_INTE,
                            cancellationToken) == "1")
                        {
                            string? defaultProductCode = await customerParameterService.GetDefaultProductCodeAsync(customerId, cancellationToken);
                            if (!string.IsNullOrEmpty(defaultProductCode))
                            {
                                OrderLineResult? lineResult = await GetLineResultAsync(customerId, defaultProductCode, cancellationToken);
                                if (lineResult == null)
                                {
                                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                                    {
                                        { "[productCode]", defaultProductCode }
                                    };

                                    throw await customExceptionService.ThrowCustomExceptionAsync(
                                        ClientErrors.DefaultProductNotFound,
                                        errorParams,
                                        cancellationToken
                                    );
                                }
                                lineResult.Quantity = 1;
                                customerOrder.Lines = new List<OrderLineResult> { lineResult };
                            }
                            else
                            {
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AtleastOneCommandLine, cancellationToken);
                            }
                        }
                        else
                        {
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AtleastOneOrderLine, cancellationToken);
                        }
                    }

                    bool blocageFactureInternational = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.OrderConsts.BLOCAGE_FACTURE_INTERNATIONAL, cancellationToken) == "0";
                    var products = await repository.GetQuery<Product>()
                            .Where(p => p.CustomerId == customerId &&
                             customerOrder.Lines.Select(x => x.Code).Contains(p.ProductCode))
                            .Select(p => new { p.Nature, p.Type, p.ProductCode })
                            .ToListAsync(cancellationToken);

                    foreach (OrderLineResult orderLine in customerOrder.Lines)
                    {
                        var product = products.Find(p => p.ProductCode == orderLine.Code);

                        if (product != null &&
                            orderLine.UnitPriceTTC == 0 &&
                            product.Nature != '2' &&
                            product.Type != 'V' &&
                            blocageFactureInternational)
                        {
                            alertInternationalPrice = true;
                            break;
                        }
                    }
                }
            }
            else if (customerOrder.Lines == null || customerOrder.Lines.Count == 0)
            {
                string defaultProductCode = await customerParameterService.GetDefaultProductCodeAsync(customerId, cancellationToken);
                if (!string.IsNullOrEmpty(defaultProductCode))
                {
                    OrderLineResult? lineResult = await GetLineResultAsync(customerId, defaultProductCode, cancellationToken);
                    if (lineResult == null)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DefaultProductCodeNotExsists, cancellationToken);
                    }
                    lineResult.Quantity = 1;
                    customerOrder.Lines = new List<OrderLineResult> { lineResult };
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AtleastOneCommandLine, cancellationToken);
                }
            }
            customerOrder.BillingAttribute.TotalItems = 0;
            customerOrder.BillingAttribute.TotalWeee = 0;

            List<ProductNature> productNatures = await repository.GetQuery<ProductNature>().ToListAsync(cancellationToken);

            int productNatureId = 0;
            //int productNaturePriority = 0;

            ProductNature orderProductnature = new ProductNature { Priority = -1 };
            if (customerOrder.Lines != null)
            {
                List<string> productCodes = new List<string>();

                foreach (OrderLineResult lineResult in customerOrder.Lines)
                {
                    ProductResult productResult = await toolsService.GetProductInformationAsync(customerId, lineResult.Code, cancellationToken);
                    if (productCodes.IndexOf(lineResult.Code) > -1)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeDuplicate, cancellationToken);
                    }
                    productCodes.Add(lineResult.Code);

                    if (lineResult.TvaRate > 0 && lineResult.CodeTVA == 0)
                    {
                        lineResult.CodeTVA = await productService.GetTvaCodeByTvaRateAsync(lineResult.TvaRate, cancellationToken);
                    }

                    if (productResult == null)
                    {
                        if (stockManagment)
                        {
                            Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "[0]", lineResult.Code }
                            };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductOrderNotExsist,
                                errorParams,
                                cancellationToken);
                        }
                        else
                        {
                            productResult = new ProductResult();

                            productResult.ProductCode = lineResult.Code;
                            productResult.BarCode = lineResult.BarCode;
                            productResult.Title = lineResult.Label;
                            productResult.Weight = lineResult.UnitWeight;
                            productResult.UnitPriceTTC = lineResult.UnitPriceTTC;
                            productResult.WeeeAmount = lineResult.WeeeAmount;
                            productResult.TvaRate = lineResult.TvaRate;

                            await productService.CreateProductAsync(customerId, productResult, cancellationToken);

                            productResult = await toolsService.GetProductInformationAsync(customerId, lineResult.Code, cancellationToken);
                        }
                    }

                    if (productResult.PreparationInstruction == 1 && (lineResult.OrderlineComplements == null || lineResult.Quantity != lineResult.OrderlineComplements.Count))
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                        {
                            { "[productCode]", lineResult.Code }
                        };

                        throw await customExceptionService.ThrowCustomExceptionAsync(
                            ClientErrors.ProductUserManual,
                            errorParams,
                            cancellationToken
                        );
                    }

                    customerOrder.DangerousGoods = productService.GetDangerousGoodsByProductNature(productResult.Nature, customerOrder.DangerousGoods);

                    ProductNature? currentProductNature = productNatures.Find(x => x.Code == productResult.Nature);

                    if (currentProductNature != null && currentProductNature.Priority > orderProductnature.Priority)
                    {
                        orderProductnature = currentProductNature;
                    }

                    lineResult.ProductId = productResult.ProductId;
                    lineResult.ProductType = productResult.ProductType;

                    if (lineResult.ProductType == "I")
                    {
                        lineResult.Instruction = lineResult.Label;
                        lineResult.Label = productResult.Title;
                    }

                    if (!string.IsNullOrEmpty(lineResult.Label) && lineResult.Label.Length > 120)
                    {
                        lineResult.Label = lineResult.Label[..120]; // C# range operator
                    }

                    productsWeight += (decimal)productResult.Weight * lineResult.Quantity;

                    if (string.IsNullOrEmpty(lineResult.Label))
                    {
                        lineResult.Label = productResult.Title;
                    }

                    if (lineResult.UnitPriceTTC == 0 && !userInterface)
                    {
                        lineResult.UnitPriceTTC = productResult.UnitPriceTTC;
                        lineResult.CodeTVA = productResult.CodeTVA;
                    }

                    bool defaultPrice = await globalCustomerService.GetParameterValueAsync(customerId,
                        AppConsts.OrderConsts.DEFAULT_PRICE_IF_ZERO, cancellationToken) == "1";

                    OrderHelper.ManageAutomaticPrice(lineResult, defaultPrice);

                    if (!stockManagment)
                    {
                        lineResult.Preparation = 1;
                        lineResult.BoxPreparation = 1;
                        lineResult.ReservedQuantity = lineResult.Quantity;
                    }

                    lineResult.UnitWeight = productResult.Weight;
                    lineResult.CustomsNomenclature = productResult.CustomsNomenclature!;
                    lineResult.OriginCountry = productResult.OriginCountry!;

                    customerOrder.BillingAttribute.TotalItems += lineResult.UnitPriceTTC * lineResult.Quantity;
                    customerOrder.BillingAttribute.TotalWeee += lineResult.WeeeAmount * lineResult.Quantity;

                    if (lineResult.OrderLineLotResult != null && lineResult.OrderLineLotResult.Count > 0)
                    {
                        if (lineResult.OrderLineLotResult.Sum(x => x.Quantity) > lineResult.Quantity)
                        {
                            Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "[productCode]", lineResult.Code }
                            };

                            throw await customExceptionService.ThrowCustomExceptionAsync(
                                ClientErrors.LotQuantityIsGreater,
                                errorParams,
                                cancellationToken
                            );
                        }

                        OrderLine? existingOrderline = await repository.GetQuery<OrderLine>()
                           .FirstOrDefaultAsync(o =>
                               o.CustomerId == customerId &&
                               o.OrderNumber == customerOrder.OrderNumber &&
                               o.ProductCode == lineResult.Code, cancellationToken);

                        if (existingOrderline != null)
                        {
                            List<OrderLineLot> lotsToDelete = await repository.GetQuery<OrderLineLot>()
                                .Where(l => l.OrderlineId == existingOrderline.OrderLineId)
                                .ToListAsync(cancellationToken);

                            if (lotsToDelete.Count > 0)
                            {
                                await repository.RemoveRangeAsync(lotsToDelete, cancellationToken: cancellationToken);
                            }
                        }

                        List<ProductLotResult> productLotResults = await GetAvailableProductLotsAsync(customerId,
                            lineResult.ProductId,
                            cancellationToken);

                        foreach (OrderLineLotResult orderLineLotResult in lineResult.OrderLineLotResult)
                        {
                            ProductLotResult? productLotResult = productLotResults.Find(x => x.ProductLotCode == orderLineLotResult.LotNumber);

                            if (productLotResult == null)
                            {
                                Dictionary<string, string> errorParams = new Dictionary<string, string>
                                {
                                    { "[lotNumber]", orderLineLotResult.LotNumber },
                                    { "[productCode]", lineResult.Code }
                                };

                                throw await customExceptionService.ThrowCustomExceptionAsync(
                                    ClientErrors.ProductLotDoesNotExist,
                                    errorParams,
                                    cancellationToken
                                );

                            }

                            orderLineLotResult.ProductLotId = productLotResult.ProductLotId;

                            int availableQuantity = productLotResult.AvailableLotQuantity -
                                await GetReservedProductLotQuantityAsync(customerId, orderLineLotResult.ProductLotId, cancellationToken);

                            if (orderLineLotResult.Quantity > availableQuantity)
                            {
                                Dictionary<string, string> errorParams = new Dictionary<string, string>
                                {
                                    { "[lotNumber]", orderLineLotResult.LotNumber },
                                    { "[productCode]", lineResult.Code }
                                };

                                throw await customExceptionService.ThrowCustomExceptionAsync(
                                    ClientErrors.ProductLotInsufficientQuantity,
                                    errorParams,
                                    cancellationToken
                                );
                            }
                        }
                    }
                    if (!customerOrder.Products.Exists(x => x.ProductCode == productResult.ProductCode))
                    {
                        customerOrder.Products.Add(productResult);
                    }

                }
                if (customerOrder.Gauge == 0)
                {
                    customerOrder.Gauge = productsWeight;
                }

                List<OrderLineResult> lineResultList = new List<OrderLineResult>(customerOrder.Lines);

                foreach (OrderLineResult? lineEntity in customerOrder.Lines.Where(l => l.ProductType == "B"))
                {
                    List<ProductResult> productEntities = await GetBundleRetailAsync(customerId, lineEntity.Code, cancellationToken);

                    foreach (ProductResult productEntity in productEntities)
                    {
                        OrderLineResult? subLineEntity = lineResultList.Find(s => s.Code == productEntity.ProductCode);

                        if (subLineEntity != null)
                        {
                            subLineEntity.Quantity += productEntity.Quantity * lineEntity.Quantity;
                            subLineEntity.BundleQuantity += productEntity.Quantity * lineEntity.Quantity;
                        }
                        else
                        {
                            lineResultList.Add(new OrderLineResult
                            {
                                ProductId = productEntity.ProductId,
                                Code = productEntity.ProductCode,
                                Quantity = productEntity.Quantity * lineEntity.Quantity,
                                BundleQuantity = productEntity.Quantity * lineEntity.Quantity,
                                Label = productEntity.Title,
                                CodeTVA = productEntity.CodeTVA,
                                UnitPriceTTC = productEntity.UnitPriceTTC
                            });
                        }
                    }
                }
                customerOrder.Lines = lineResultList.ToList();
            }
            int phoneFlag = 0;
            if (!string.IsNullOrEmpty(customerOrder.DeliveryAddress.MobilePhone))
            {
                phoneFlag = 1;
            }
            if (stockManagment && customerOrder.StateCode != "101")
            {
                customerOrder.StateCode = "10";
            }
            else
            {
                customerOrder.StateCode = "101";
            }
            if (string.IsNullOrEmpty(customerOrder.OrderNumberMother))
            {
                customerOrder.OrderNumberMother = customerOrder.OrderNumber;
            }
            if (customerOrder.BillingAttribute.TotalOrder == 0 || !newOrder)
            {
                customerOrder.BillingAttribute.TotalOrder = customerOrder.BillingAttribute.TotalItems;
                customerOrder.BillingAttribute.TotalOrder += customerOrder.BillingAttribute.ShipmentPrice;
                customerOrder.BillingAttribute.TotalOrder -= customerOrder.BillingAttribute.Discount;
            }
            customerOrder.BillingAttribute.TotalItemsDiscount = customerOrder.BillingAttribute.TotalItems - customerOrder.BillingAttribute.Discount;
            int customerTvaRateId = await taxService.GetCustomerTvaRateIdAsync(customerId, cancellationToken);
            string customerTvaCode = await taxService.GetTvaCodeByIdAsync(customerTvaRateId, cancellationToken);

            List<TaxRate> taxRates = await repository
                                    .GetQuery<TaxRate>()
                                    .AsNoTracking()
                                    .ToListAsync(cancellationToken);

            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.CarrierTvaCode))
            {
                if (customerOrder.BillingAttribute.ShipmentPriceTaxRate.HasValue)
                {
                    customerOrder.BillingAttribute.CarrierTvaCode = taxRates
                        .Find(x => x.DefaultRate == customerOrder.BillingAttribute.ShipmentPriceTaxRate.Value)?.Code ?? "0";
                    //await GetTvaCodeByRateAsync(customerOrder.BillingAttribute.ShipmentPriceTaxRate.Value, cancellationToken);
                }
                else
                {
                    customerOrder.BillingAttribute.CarrierTvaCode = "0";
                    if (europeanCountry)
                    {
                        customerOrder.BillingAttribute.CarrierTvaCode = customerTvaCode;
                    }
                }
            }
            customerOrder.BillingAttribute.ShipmentPriceTaxRate = taxRates
                        .Where(x => x.Code == customerOrder.BillingAttribute.CarrierTvaCode)
                        .Select(x => (decimal?)x.DefaultRate)
                        .FirstOrDefault();
            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.DiscountTvaCode))
            {
                if (customerOrder.BillingAttribute.DiscountTaxRate.HasValue)
                {
                    customerOrder.BillingAttribute.DiscountTvaCode = taxRates
                        .Find(x => x.DefaultRate == customerOrder.BillingAttribute.DiscountTaxRate.Value)?.Code ?? "0";
                    //await GetTvaCodeByRateAsync(customerOrder.BillingAttribute.DiscountTaxRate.Value, cancellationToken);
                }
                else
                {
                    customerOrder.BillingAttribute.DiscountTvaCode = "0";
                    if (europeanCountry)
                    {
                        customerOrder.BillingAttribute.DiscountTvaCode = customerTvaCode;
                    }
                }
            }
            customerOrder.BillingAttribute.DiscountTaxRate = taxRates
                .Where(x => x.Code == customerOrder.BillingAttribute.DiscountTvaCode)
                .Select(x => (decimal?)x.DefaultRate)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.Currency))
            {
                customerOrder.BillingAttribute.Currency = "EUR";
            }

            if (customerOrder.Lines != null)
            {
                int sequentialNumber = 0;
                foreach (OrderLineResult lineEntity in customerOrder.Lines)
                {
                    sequentialNumber++;
                    lineEntity.SequentialNumber = sequentialNumber;

                    if (lineEntity.UnitPriceTTC > 0)
                    {
                        if (lineEntity.CodeTVA > 0)
                        {
                            TaxRate? matchedTaxRate = taxRates
                                .Find(x => x.Code == lineEntity.CodeTVA.ToString()!);

                            if (matchedTaxRate == null)
                            {
                                Dictionary<string, string> errorParams = new Dictionary<string, string>
                                {
                                    { "[productCode]", lineEntity.Code }
                                };

                                throw await customExceptionService.ThrowCustomExceptionAsync(
                                    ClientErrors.UnknownVatCodeForProduct,
                                    errorParams,
                                    cancellationToken
                                );
                            }

                            lineEntity.TvaRate = matchedTaxRate.DefaultRate;
                            lineEntity.UnitPriceHT = lineEntity.UnitPriceTTC / (1 + matchedTaxRate.DefaultRate / 100);
                            lineEntity.DiscountedUnitPriceHT = lineEntity.DiscountedUnitPriceTTC / (1 + matchedTaxRate.DefaultRate / 100);
                        }
                        else
                        {
                            lineEntity.UnitPriceHT = lineEntity.UnitPriceTTC;
                            lineEntity.DiscountedUnitPriceHT = lineEntity.DiscountedUnitPriceTTC;
                        }

                        customerOrder.BillingAttribute.TotalItemsHT += lineEntity.UnitPriceHT * lineEntity.Quantity;
                    }

                    if (!europeanCountry && customerOrder.DeliveryAddress.Country != "GB" && customerOrder.DeliveryAddress.Country != "CH")
                    {
                        lineEntity.TvaRate = 0;
                        lineEntity.CodeTVA = 0;
                    }
                }
            }
            if (customerOrder.BillingAttribute.Discount > 0)
            {
                customerOrder.BillingAttribute.DiscountHT = customerOrder.BillingAttribute.Discount / (1 + customerOrder.BillingAttribute.DiscountTaxRate.Value / 100);
            }

            if (customerOrder.BillingAttribute.ShipmentPrice > 0)
            {
                customerOrder.BillingAttribute.ShipmentPriceHT = customerOrder.BillingAttribute.ShipmentPrice / (1 + customerOrder.BillingAttribute.ShipmentPriceTaxRate.Value / 100);
            }

            if (customerOrder.BillingAttribute.TotalItemsHT > 0)
            {
                customerOrder.BillingAttribute.TotalItemsDiscountHT = customerOrder.BillingAttribute.TotalItemsHT - customerOrder.BillingAttribute.DiscountHT;
                customerOrder.BillingAttribute.TotalOrderHT = customerOrder.BillingAttribute.TotalItemsDiscountHT + customerOrder.BillingAttribute.ShipmentPriceHT;
            }
            if (string.IsNullOrEmpty(customerOrder.Nature) || await globalCustomerService.GetParameterValueAsync(customerId, "nature_auto", cancellationToken) == "1")
            {
                try
                {
                    customerOrder.Nature = await orderNatureService.GetOrderNatureAsync(customerId, customerOrder, cancellationToken);
                }
                catch
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AnomalyCalculationNatureOrder, cancellationToken);

                }
            }
            else
            {
                if (!await orderNatureService.OrderNatureExistAsync(customerId, customerOrder.Nature, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NatureCommadDoesNotExsist, cancellationToken);
                }
            }
            OrderNature? ordernature = await orderNatureService.GetOrderNatureByCodeAsync(customerId,
                                        customerOrder.Nature,
                                        cancellationToken);

            if (ordernature == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNatureNotFound, cancellationToken);
            }

            int? customerBrandId = await brandService.GetBrandIdByCodeAsync(customerId, customerOrder!.BrandCode!, cancellationToken);

            if (customerBrandId == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BrandNotFound, cancellationToken);
            }

            if (await customerParameterService.UseTransportPLANV2Async(customerId, cancellationToken))
            {
                //Build
                TransportPlanEvaluatedResult transportPlanEvaluatedEntity = OrderHelper.BuildTransportPlanEvaluatedEntity(customerOrder, userInterface);
                //Evaluate
                await expeditionService.EvaluateTransportPlanAsync(transportPlanEvaluatedEntity);
                //Actions
                customerOrder.CarrierCode = transportPlanEvaluatedEntity.CrosslogCarrierServiceCode;
                customerOrder.ServiceCode = transportPlanEvaluatedEntity.CrosslogCarrierServiceCode;

            }
            else
            {
                if (!userInterface)
                {
                    customerOrder.ServiceCode = customerOrder.CarrierCode;
                    customerOrder.CarrierCode = await orderSharedService.GetCarrierCodeAsync(
                        customerId, customerOrder.CarrierCode, customerOrder.DeliveryAddress.Country, productsWeight,
                        customerOrder.BillingAttribute.TotalItems, customerOrder.DeliveryAddress.ZipCode,
                        phoneFlag, productNatureId, ordernature.OrderNatureId, customerBrandId.Value, cancellationToken);
                }
                else
                {
                    var validateRequest = new ValidateCarrierCodeRequest
                    {
                        CustomerId = customerId,
                        CarrierCode = customerOrder.CarrierCode,
                        CountryCode = customerOrder.DeliveryAddress.Country,
                        ProductsWeight = productsWeight,
                        ProductsAmount = customerOrder.BillingAttribute.TotalItems,
                        ZipCode = customerOrder.DeliveryAddress.ZipCode,
                        PhoneFlag = phoneFlag,
                        ProductNatureId = productNatureId,
                        OrderNatureId = ordernature.OrderNatureId,
                        BrandId = customerBrandId.Value
                    };

                    if (!await orderSharedService.ValidateCarrierCodeAsync(validateRequest, cancellationToken))
                    {
                        customerOrder.CarrierCode = "";
                    }
                }
            }
            if (string.IsNullOrEmpty(customerOrder.CarrierCode))
            {
                if (!await orderCarrierService.ExistCarrierServiceErrorAsync(customerId, carrierCode, customerOrder.OrderNumber, cancellationToken))
                {
                    await orderCarrierService.CreateCarrierServiceErrorAsync(customerId, carrierCode, customerOrder.OrderNumber, cancellationToken);
                }
                StringBuilder messageBuilder = new StringBuilder();
                messageBuilder
                              .Append(' ')
                              .Append(carrierCode)
                              .Append(", code pays : ")
                              .Append(customerOrder.DeliveryAddress.Country);
                if (customerOrder.DeliveryAddress.Country == "FR")
                {
                    messageBuilder.Append(", code postal : ").Append(customerOrder.DeliveryAddress.ZipCode);
                }
                if (productsWeight > 0)
                {
                    messageBuilder.Append(", poids produit : ").Append(productsWeight);
                }
                if (customerOrder.BillingAttribute.TotalItems != 0)
                {
                    messageBuilder.Append(", montant total : ").Append(customerOrder.BillingAttribute.TotalItems);
                }
                messageBuilder.Append('.');

                string message = messageBuilder.ToString();

                if (!await orderCarrierService.ExistCarrierServiceCodeAsync(customerId, carrierCode, cancellationToken))
                {
                    string customerMail = await customerParameterService.GetEmailErrorIntegrationAsync(customerId, cancellationToken);

                    if (!string.IsNullOrEmpty(customerMail))
                    {
                        string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
                        string messageMail = $"Une erreur de code service transport pour le client {customerCode} sur la commande {customerOrder.OrderNumber} empêche son intégration.{Environment.NewLine}{Environment.NewLine}{message}";
                        var mailRequest = new MailRequest
                        {
                            ToEmails = new List<string> { customerMail },
                            Subject = $"{customerCode} - Erreur d'intégration service transport",
                            Body = messageMail,
                            Attachments = new List<IFormFile>()
                        };

                        var result = await mailService.SendEmailAsync(mailRequest);

                        if (!result.IsSuccess)
                        {
                            return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CarrierServiceIntegrationEmailFailed, cancellationToken));
                        }
                    }
                }
            }
            else
            {
                await orderCarrierService.DeleteCarrierServiceErrorAsync(customerId, customerOrder.OrderNumber, cancellationToken);
            }
            if (await customerParameterService.UseTransportPLANV2Async(customerId, cancellationToken))
            {
                //Do nothing for now, wiating for tests.
            }
            else
            {
                string carrierCodeOptimized = CarrierHelper.GetCarrierCodeOptimized(customerOrder.CarrierCode, customerOrder.DeliveryAddress.Country, customerOrder.DeliveryAddress.Email, customerOrder.DeliveryAddress.MobilePhone, customerOrder.DeliveryAddress.PickupPointNumber);

                if (customerOrder.CarrierCode != carrierCodeOptimized)
                {
                    var validateRequest = new ValidateCarrierCodeRequest
                    {
                        CustomerId = customerId,
                        CarrierCode = customerOrder.CarrierCode,
                        CountryCode = customerOrder.DeliveryAddress.Country,
                        ProductsWeight = productsWeight,
                        ProductsAmount = customerOrder.BillingAttribute.TotalItems,
                        ZipCode = customerOrder.DeliveryAddress.ZipCode,
                        PhoneFlag = phoneFlag,
                        ProductNatureId = productNatureId,
                        OrderNatureId = ordernature.OrderNatureId,
                        BrandId = customerBrandId.Value
                    };
                    if (await orderSharedService.ValidateCarrierCodeAsync(validateRequest, cancellationToken))
                    {
                        customerOrder.CarrierCode = carrierCodeOptimized;
                    }
                }
            }
            if (await orderCarrierService.IsCarrierPickupPointAsync(customerOrder.CarrierCode, cancellationToken))
            {
                if (string.IsNullOrEmpty(customerOrder.DeliveryAddress.PickupPointNumber))
                {
                    string SetClosestPickUpPoint = await globalCustomerService.GetParameterValueAsync(customerOrder.CustomerId, AppConsts.OrderConsts.SET_CLOSEST_PICKUP_POINT, cancellationToken);
                    if (SetClosestPickUpPoint == "0")
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CarrierMandatory, cancellationToken);
                    }
                    else
                    {
                        DeliveryAddressResult pickupPointAddress = await SetAndGetSelectedPickupPointInformationsAsync(customerOrder, cancellationToken);
                        customerOrder.DeliveryAddress.PickupPointNumber = pickupPointAddress.PickupPointNumber;
                        customerOrder.DeliveryAddress.PickupPointName = pickupPointAddress.PickupPointName;
                        customerOrder.DeliveryAddress.PickupPointAddress1 = pickupPointAddress.PickupPointAddress1;
                        customerOrder.DeliveryAddress.PickupPointAddress2 = pickupPointAddress.PickupPointAddress2;
                        customerOrder.DeliveryAddress.PickupPointZipCode = pickupPointAddress.PickupPointZipCode;
                        customerOrder.DeliveryAddress.PickupPointCity = pickupPointAddress.PickupPointCity;
                        customerOrder.DeliveryAddress.PickupPointCountry = pickupPointAddress.PickupPointCountry;
                    }
                }
                else
                {
                    try
                    {
                        DeliveryAddressResult pickupPointAddress = await GetPickupPointAddressInformationsAsync(customerOrder.CarrierCode, customerOrder.DeliveryAddress.Country, customerOrder.DeliveryAddress.PickupPointNumber, customerId, cancellationToken);
                        customerOrder.DeliveryAddress.PickupPointNumber = pickupPointAddress.PickupPointNumber;
                        customerOrder.DeliveryAddress.PickupPointName = pickupPointAddress.PickupPointName;
                        customerOrder.DeliveryAddress.PickupPointAddress1 = pickupPointAddress.PickupPointAddress1;
                        customerOrder.DeliveryAddress.PickupPointAddress2 = pickupPointAddress.PickupPointAddress2;
                        customerOrder.DeliveryAddress.PickupPointZipCode = pickupPointAddress.PickupPointZipCode;
                        customerOrder.DeliveryAddress.PickupPointCity = pickupPointAddress.PickupPointCity;
                        customerOrder.DeliveryAddress.PickupPointCountry = pickupPointAddress.PickupPointCountry;
                    }
                    catch
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RelayPointNotExsist, cancellationToken);
                    }
                }
            }
            else
            {
                customerOrder.DeliveryAddress.PickupPointNumber = "";
                customerOrder.DeliveryAddress.PickupPointAddress1 = "";
                customerOrder.DeliveryAddress.PickupPointAddress2 = "";
                customerOrder.DeliveryAddress.PickupPointZipCode = "";
                customerOrder.DeliveryAddress.PickupPointCity = "";
                customerOrder.DeliveryAddress.PickupPointCountry = "";
                customerOrder.DeliveryAddress.PickupPointName = "";
            }
            // 1. Load Carrier by CarrierCode
            Carrier? carrier = await orderCarrierService.GetCarrierByCodeAsync(customerOrder.CarrierCode, cancellationToken);

            if (carrier == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CarrierNotFound, cancellationToken);

            // 2. Validate CarrierOptionCode if required
            if (carrier.CarrierOptionRequired == 1)
            {
                if (string.IsNullOrEmpty(customerOrder.CarrierOptionCode))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OptionCodeRequired, cancellationToken);
                }

                bool carrierOptionExists = await repository.GetQuery<CarrierOption>()
                    .AnyAsync(co => co.Code == customerOrder.CarrierOptionCode, cancellationToken);

                if (!carrierOptionExists)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OptionCodeInvalid, cancellationToken);
                }
            }

            // 3. Set MonitorState based on CarrierParameters
            if (customerOrder.MonitorState == 0)
            {
                CarrierParameter? carrierParams = await repository.GetQuery<CarrierParameter>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.CarrierId == carrier.CarrierId, cancellationToken);

                customerOrder.MonitorState = null;

                if (carrierParams != null && carrierParams.Monitoring == 1)
                {
                    customerOrder.MonitorState = 0;
                }
            }
            int preparationDays = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId,
                AppConsts.OrderConsts.PREPARATION_DAYS,
                cancellationToken,
                customerOrder.Nature), CultureInfo.InvariantCulture);

            if (customerOrder.AppointmentDate.HasValue)
            {
                CarrierDelay? carrierDelay = await repository.GetQuery<CarrierDelay>()
                .Where(cd => cd.CarrierId == carrier.CarrierId)
                .FirstOrDefaultAsync(cancellationToken);

                if (carrierDelay != null)
                {
                    preparationDays += carrierDelay.DeliveryDelay / 24;

                    DateTime deliveryDate = customerOrder.AppointmentDate.Value;
                    customerOrder.PreparationDate = customerOrder.AppointmentDate.Value.AddDays(-preparationDays);

                    int weekendDayCount = 0;

                    while (OrderHelper.BankHoliday(customerOrder.PreparationDate.Value))
                    {
                        customerOrder.PreparationDate = customerOrder.PreparationDate.Value.AddDays(-1);
                        weekendDayCount--;
                    }

                    TimeSpan dayCount = deliveryDate.Subtract(customerOrder.PreparationDate.Value);

                    for (int i = 0; i < dayCount.Days + 1; i++)
                    {
                        if (OrderHelper.BankHoliday(deliveryDate))
                        {
                            weekendDayCount++;
                        }
                        deliveryDate = deliveryDate.AddDays(-1);
                    }

                    customerOrder.PreparationDate = customerOrder.AppointmentDate.Value.AddDays(-weekendDayCount).AddDays(-preparationDays);

                    while (OrderHelper.BankHoliday(customerOrder.PreparationDate.Value))
                    {
                        customerOrder.PreparationDate = customerOrder.PreparationDate.Value.AddDays(-1);
                    }
                }
            }
            if (newOrder)
            {
                customerOrder.PlanningBlocked = 0;
                await CheckOrderPlanningBlockedAsync(customerOrder, cancellationToken);
            }

            if (customerOrder.RunLogisticDate == null)
            {
                if (customerOrder.CreatedDate > DateTime.MinValue)
                {
                    customerOrder.RunLogisticDate = customerOrder.CreatedDate;
                }
                else
                {
                    customerOrder.RunLogisticDate = DateTime.Now;
                }
            }

            if (customerOrder.RunLogisticPriority is null)
            {
                customerOrder.RunLogisticPriority = 0;
            }

            if (alertInternationalPrice && carrier.InternationalPriceRequired == 1 && await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.OrderConsts.DEFAULT_PRICE_IF_ZERO, cancellationToken) != "1")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InternationalShipmentsEUMandatory, cancellationToken);
            }

            if (string.IsNullOrEmpty(customerOrder.Language))
            {
                customerOrder.Language = await globalCustomerService.GetParameterValueAsync(customerId,
                                    AppConsts.OrderConsts.DEFAULT_LANGUAGE,
                                    cancellationToken,
                                    customerOrder.Nature);
            }

            int languageId = await GetLanguageIdAsync(customerOrder.Language, cancellationToken);
            if (languageId == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LanguageCodeNotExsists, cancellationToken);
            }

            if (!await brandService.BrandExistAsync(customerId, customerOrder.BrandCode, languageId, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BrandCodeLanguageNotExsists, cancellationToken);
            }

            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.BillType))
            {
                customerOrder.BillingAttribute.BillType = await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.DEFAUT_TYPE_FACTURE,
                    cancellationToken,
                    customerOrder.Nature);
            }
            else
            {
                customerOrder.BillingAttribute.BillType = OrderHelper.NormalizeBillType(customerOrder.BillingAttribute.BillType);
            }

            if (await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.OrderConsts.BLOCAGE_AUTO_COMMANDE, cancellationToken, customerOrder.Nature) == "1")
            {
                customerOrder.LockCode = 1;
            }

            if (stockManagment && customerOrder.StateCode != "101")
            {
                await CreateCustomerOrderMovementAsync(customerId, customerOrder.OrderNumber, cancellationToken);
                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                {
                    OrderNumber = customerOrder.OrderNumber,
                    EventCode = "10",
                    Comment = "",
                    OrderState = "10",
                    LockCode = customerOrder.LockCode.ToString(CultureInfo.InvariantCulture)
                }, true, cancellationToken);
            }
            else
            {
                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                {
                    OrderNumber = customerOrder.OrderNumber,
                    EventCode = "10",
                    Comment = "",
                    OrderState = "101",
                    LockCode = customerOrder.LockCode.ToString(CultureInfo.InvariantCulture)
                }, true, cancellationToken);
            }

            if (customerOrder.BillingAttribute.DdpFlag == "0.0")
            {
                customerOrder.BillingAttribute.DdpFlag = "DAP";
            }

            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.DdpFlag))
            {
                string incoterm = await orderCarrierService.GetCarrierCountryIncotermAsync(customerId,
                    deliveryCountry.CountryId,
                    carrier.CarrierId,
                    cancellationToken);

                if (string.IsNullOrEmpty(incoterm))
                {
                    incoterm = "DAP";
                }
                customerOrder.BillingAttribute.DdpFlag = incoterm;
            }


            if (!(carrier.CollectName == "UPS" && customerOrder.BillingAttribute.DdpFlag.ToUpper(CultureInfo.InvariantCulture) == "SDT"))
            {
                CarrierIncoterm? carrierIncoterm = await repository
                .GetQuery<CarrierIncoterm>()
                .AsNoTracking()
                    .Where(ci => ci.CarrierId == carrier.CarrierId && ci.IncotermInternal == customerOrder.BillingAttribute.DdpFlag)
                    .FirstOrDefaultAsync(cancellationToken);

                if (carrierIncoterm == null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.IncotermCodeNotFoundForCarrier, cancellationToken);
                }

                customerOrder.BillingAttribute.DdpFlag = carrierIncoterm.IncotermCarrier;
            }

            await PreparSpecificOrderAsync(customerId, customerOrder, cancellationToken);
            await orderCarrierService.CheckCarrierIfManagedByCustomerAsync(customerId, customerOrder, newOrder, cancellationToken);
            return Result.Success();
        }
        #endregion

        #region CheckOrderPlanningBlockedAsync
        private async Task<bool> CheckOrderPlanningBlockedAsync(CreateOrderCommand customerOrder, CancellationToken cancellationToken)
        {
            if (await orderCarrierService.IsCarrierPlanningBlockedAsync(customerOrder.CarrierCode, cancellationToken))
            {
                customerOrder.PlanningBlocked = 0;
                if (string.IsNullOrWhiteSpace(customerOrder.DeliveryAddress.MobilePhone))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.MobileNoNotProvided, cancellationToken);
                }
            }
            return true;
        }
        #endregion

        #region CreateCustomerOrderMovementAsync
        public async Task<StockMovement> CreateCustomerOrderMovementAsync(int customerId, string customerOrder, CancellationToken cancellationToken = default)
        {
            StockMovement stockMovement = new StockMovement
            {
                CustomerId = customerId,
                Code = customerOrder,
                Date = DateTime.Now,
                Type = 1
            };

            await repository.AddAsync(stockMovement, cancellationToken: cancellationToken);
            return stockMovement;
        }
        #endregion

        #region PreparSpecificOrderAsync
        private async Task<CreateOrderCommand> PreparSpecificOrderAsync(int customerId, CreateOrderCommand customerOrderEntity, CancellationToken cancellationToken = default)
        {
            List<int> lvmCustomerIds = new List<int> { 55, 56, 57, 58, 59, 60, 61, 62, 63 };

            if (lvmCustomerIds.Contains(customerId))
            {
                customerOrderEntity = await PrepareOrderAsync(customerId, customerOrderEntity, cancellationToken);
            }

            return customerOrderEntity;
        }
        #endregion

        #region PrepareOrderAsync
        private async Task<CreateOrderCommand> PrepareOrderAsync(int customerId, CreateOrderCommand customerOrder, CancellationToken cancellationToken = default)
        {
            if (customerOrder.CarrierCode == "355" && customerId == 59 &&
                !string.IsNullOrEmpty(customerOrder.DeliveryAddress?.Email))
            {
                string[] emailParts = customerOrder.DeliveryAddress.Email.Split('@');
                if (emailParts.Length > 1 && emailParts[0].ToLower(CultureInfo.InvariantCulture).StartsWith("store_", StringComparison.Ordinal))
                {
                    string storeId = emailParts[0].Split('_')[1];
                    List<ParameterResult> parameters = customerOrder.Parameters?.ToList() ?? new List<ParameterResult>();
                    parameters.Add(new ParameterResult
                    {
                        Key = "StoreID",
                        Value = storeId
                    });
                    customerOrder.Parameters = parameters.ToList();
                }
            }

            if (string.IsNullOrEmpty(customerOrder.BillingAttribute.Currency))
            {
                string? defaultCurrency = await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.OrderConsts.DEFAULT_CURRENCY, cancellationToken);

                if (!string.IsNullOrEmpty(defaultCurrency))
                {
                    customerOrder.BillingAttribute.Currency = defaultCurrency;
                }
            }

            return customerOrder;
        }
        #endregion

        #region GetBillingAddressAsync
        public async Task<BillingAddressResult> GetBillingAddressAsync(string orderNumber, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;

            BillingAddress? billingAddress = await repository.GetQuery<BillingAddress>()
                                .AsNoTracking()
                                .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, ctx);

            return billingAddress.Adapt<BillingAddressResult>();
        }
        #endregion

        #region AnonymizeCustomerOrderAsync
        public async Task<bool> AnonymizeCustomerOrderAsync(string orderNumber, CancellationToken ctx = default)
        {
            GetOrdersResult orderData = await GetCustomerOrderAsync(new GetByOrderNumberQuery
            {
                OrderNumber = orderNumber
            }, ctx);

            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(ctx);

            string entitySerialized = JsonSerializer.Serialize(orderData);

            try
            {
                return await repository.ExecuteInTransactionAsync(async () =>
                {
                    DeliveryAddress deliveryAddress = await repository.GetQuery<DeliveryAddress>()
                                                       .FirstAsync(x => x.OrderNumber == orderNumber
                                                       && x.CustomerId == customerId, ctx);

                    deliveryAddress.FirstName = "XXX";
                    deliveryAddress.LastName = "XXX";
                    deliveryAddress.CorporateName = "XXX";
                    deliveryAddress.Address1 = "XXX";
                    deliveryAddress.Address2 = "XXX";
                    deliveryAddress.Address3 = "XXX";
                    deliveryAddress.ZipCode = "XXX";
                    deliveryAddress.City = "XXX";
                    deliveryAddress.Phone1 = "XXX";
                    deliveryAddress.Phone2 = "XXX";
                    deliveryAddress.Email = "XXX";
                    deliveryAddress.MobilePhone = "XXX";
                    deliveryAddress.Phone1 = "XXX";
                    deliveryAddress.Phone2 = "XXX";
                    deliveryAddress.Phone3 = "XXX";
                    await repository.UpdateAsync(deliveryAddress, false);

                    orderData.DeliveryAddress = deliveryAddress.Adapt<DeliveryAddressResult>();

                    BillingAddress billingAddress = await repository.GetQuery<BillingAddress>()
                                                    .FirstAsync(x => x.OrderNumber == orderNumber
                                                     && x.CustomerId == customerId, ctx);

                    billingAddress.FirstName = "XXX";
                    billingAddress.LastName = "XXX";
                    billingAddress.CorporateName = "XXX";
                    billingAddress.Address1 = "XXX";
                    billingAddress.Address2 = "XXX";
                    billingAddress.Address3 = "XXX";
                    billingAddress.ZipCode = "XXX";
                    billingAddress.City = "XXX";
                    billingAddress.Phone1 = "XXX";
                    billingAddress.Phone2 = "XXX";
                    billingAddress.Email = "XXX";
                    billingAddress.MobilePhone = "XXX";
                    billingAddress.Phone1 = "XXX";
                    billingAddress.Phone2 = "XXX";
                    billingAddress.Phone3 = "XXX";
                    await repository.UpdateAsync(billingAddress, false);

                    orderData.BillingAddress = billingAddress.Adapt<BillingAddressResult>();

                    await repository.SaveChangesAsync(ctx);


                    await CreateLogAsync(customerId, 0, 1, orderNumber, 0, "", entitySerialized, login, ctx);
                    return true;
                }, ctx);
            }
            catch (Exception ex)
            {
                await CreateLogAsync(customerId, 0, 1, orderNumber, 1, ex.Message, entitySerialized, login, ctx);
                return false;
            }
        }
        #endregion

        #region CreateLogAsync
        public async Task CreateLogAsync(int customerId, int type, int action, string entityCode, int state, string message, string entitySerialized, string login, CancellationToken ctx)
        {
            UserInfoResult? user = await globalCustomerService.GetCurrentUserAsync(ctx);
            if (user == null || !user.TraceFlow)
                return;

            Trace traceToSearch = new Trace
            {
                CustomerId = customerId,
                Type = type,
                Code = entityCode,
                State = state,
                Action = action
            };

            Trace lastTrace = await toolsService.GetTheLastTraceByInformationsAsync(traceToSearch, ctx);

            if (lastTrace != null)
            {
                if (!string.Equals(lastTrace.Content, entitySerialized, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(lastTrace.Message, message, StringComparison.OrdinalIgnoreCase) ||
                    lastTrace.UpdatedLogin != null && !string.Equals(lastTrace.UpdatedLogin, login, StringComparison.OrdinalIgnoreCase))
                {
                    await toolsService.CreateLogAsync(customerId, type, action, entityCode, state, message, entitySerialized, login);
                }
                else
                {
                    lastTrace.UpdatedLogin = login;
                    lastTrace.UpdatedDate = DateTime.Now;
                    lastTrace.UpdatedCount++;
                    await repository.UpdateAsync(lastTrace, cancellationToken: ctx);
                }
            }
            else
            {
                await toolsService.CreateLogAsync(customerId, type, action, entityCode, state, message, entitySerialized, login);

                if (state == 1 && (type == 0 || type == 2))
                {
                    string typeLabel = string.Empty;
                    string actionLabel = string.Empty;

                    switch (type)
                    {
                        case 0:
                            typeLabel = "Commande client";
                            break;
                        case 1:
                            typeLabel = "Produit";
                            break;
                        case 2:
                            typeLabel = "Commande fournisseur";
                            break;
                    }
                    switch (action)
                    {
                        case 0:
                            actionLabel = "Création";
                            break;
                        case 1:
                            actionLabel = "Modification";
                            break;
                    }

                    string emailErrorIntegration = await customerParameterService.GetEmailErrorIntegrationAsync(customerId, ctx);

                    if (!string.IsNullOrEmpty(emailErrorIntegration))
                    {
                        string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);

                        string errorSubject = $"{customerCode} - Erreur {typeLabel} : {entityCode}";

                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("Une erreur est survenue lors de la mise à jour d'une donnée dans Crossdesk. Vous trouverez ci-dessous le détail de ces informations et en pièce jointe le détail du flux.")
                          .AppendLine()
                          .AppendLine($"Type : {typeLabel}")
                          .AppendLine($"Action : {actionLabel}")
                          .AppendLine($"Identifiant : {entityCode}")
                          .AppendLine($"Login : {login}")
                          .AppendLine($"Message : {message}")
                          .AppendLine()
                          .AppendLine("Un tableau de bord reprenant l'ensemble des informations citées ci-dessus est disponible sur votre extranet. Si vous n'y avez pas accès, n'hésitez pas à nous contacter.")
                          .AppendLine()
                          .AppendLine("Cordialement,")
                          .AppendLine("Votre service client.")
                          .AppendLine("01 75 06 15 00");

                        string errorReport = sb.ToString();


                        try
                        {
                            var attachments = new List<IFormFile>();

                            if (!string.IsNullOrEmpty(entitySerialized))
                            {
                                var bytes = Encoding.UTF8.GetBytes(entitySerialized);
                                var stream = new MemoryStream(bytes);
                                var formFile = new FormFile(stream, 0, bytes.Length, null, "Content.xml")
                                {
                                    Headers = new HeaderDictionary(),
                                    ContentType = "text/xml"
                                };

                                attachments.Add(formFile);
                            }

                            var mailRequest = new MailRequest
                            {
                                ToEmails = new List<string> { emailErrorIntegration },
                                Subject = errorSubject,
                                Body = errorReport.Replace("\r\n", "<br/>"),
                                Attachments = attachments
                            };

                            var result = await mailService.SendEmailAsync(mailRequest);

                            if (!result.IsSuccess)
                            {
                                Dictionary<string, string> errorParams = new Dictionary<string, string>();

                                throw await customExceptionService.ThrowCustomExceptionAsync(
                                    ClientErrors.ErrorNotificationEmailFailed,
                                    errorParams,
                                    ctx
                                );
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error sending error report email: {ex.Message}");
                        }

                    }
                }
            }

            if (state == 0)
            {
                Trace trace = new();
                trace.CustomerId = customerId;
                trace.Type = type;
                trace.Code = entityCode;
                trace.Error = 0;
                await repository.UpdateAsync(trace, cancellationToken: ctx);
            }

        }
        #endregion

        #region SetOrderLockAsync
        public async Task<Result> SetOrderLockAsync(string orderNumber, string lockCode, string comment = "", CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;

            int affectedRows = await repository.GetQuery<Order>()
                               .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                               .ExecuteUpdateAsync(x => x.SetProperty(o => o.LockCode, lockCode), ctx);

            if (affectedRows == 0) return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNoNotExist, ctx));

            string stateCode = await repository.GetQuery<Order>()
                               .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                               .Select(x => x.StateCode)
                               .FirstAsync(ctx);

            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
            {
                OrderNumber = orderNumber,
                EventCode = "20",
                Comment = comment,
                OrderState = stateCode,
                LockCode = lockCode
            }, true, ctx);

            MessageResult message = lockCode == "1" ? SuccessResult.OrderLocked : SuccessResult.OrderUnLocked;
            Result result = Result.Success(message: await messageService.GetLocalizedMessageAsync(message, ctx), data: lockCode == "1");
            return result;
        }
        #endregion

        #region AddCommentAsync
        public async Task<Result> AddCommentAsync(AddCommentCommand command, CancellationToken ctx)
        {
            List<EventResult> events = await orderSharedService.GetOrderEventsAsync(new GetOrderEventsQuery
            {
                OrderNumber = command.OrderNumber
            }, ctx);

            if (events == null || events.Count == 0) return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NoEventFound, ctx));

            int eventId = events.OrderByDescending(x => x.Id).First().Id;
            int customerId = userContext.CustomerId;

            Order? order = await repository.GetQuery<Order>()
                          .FirstOrDefaultAsync(x => x.OrderNumber == command.OrderNumber
                          && x.CustomerId == customerId, ctx);

            if (order == null) return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNoNotExist, ctx));

            Event? @event = await repository.GetQuery<Event>()
                           .FirstOrDefaultAsync(x => x.EventId == eventId, ctx);

            AddCommentRestult result = new();
            result.OrderNumber = command.OrderNumber;
            result.EventId = eventId;
            if (@event != null)
            {
                result.Comment = command.Comment;
                @event.Comment = command.Comment;
                await repository.UpdateAsync(@event, cancellationToken: ctx);
            }

            List<string> userRoles = userContext.UserRoles;
            if (order.StateCode != command.OrderStateCode && userContext.IsSuperAdmin)
            {
                result.StateCode = command.OrderStateCode;
                order.StateCode = command.OrderStateCode;
                await repository.UpdateAsync(order, cancellationToken: ctx);
                await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                {
                    OrderNumber = order.OrderNumber,
                    EventCode = "20",
                    Comment = command.Comment,
                    OrderState = order.StateCode,
                    LockCode = "0",
                    Date = command.Date
                }, true, ctx);

            }

            return Result.Success(result);
        }
        #endregion

        #region SetAndGetSelectedPickupPointInformationsAsync
        public async Task<DeliveryAddressResult> SetAndGetSelectedPickupPointInformationsAsync(GetOrdersResult customerOrder, CancellationToken cancellationToken = default)
        {
            DeliveryAddressResult deliveryAddressEntity = new DeliveryAddressResult();
            try
            {
                string? maxDistance = await globalCustomerService.GetParameterValueAsync(customerOrder.CustomerId, "MAX_DISTANCE_SET_CMS_CLOSEST_P", cancellationToken);
                int maxDistanceSetClosestPickupPoint = 0;
                if (!string.IsNullOrEmpty(maxDistance))
                {
                    int.TryParse(maxDistance, out maxDistanceSetClosestPickupPoint);
                }
                CartographyResult.DeliveryAddress deliveryAddress = new CartographyResult.DeliveryAddress();
                deliveryAddress.Address1 = customerOrder.DeliveryAddress.Address1;
                deliveryAddress.ZipCode = customerOrder.DeliveryAddress.ZipCode;
                deliveryAddress.City = customerOrder.DeliveryAddress.City;
                deliveryAddress.Province = customerOrder.DeliveryAddress.Province;
                deliveryAddress.Country = customerOrder.DeliveryAddress.Country;
                string customerGuid = await quickAccessService.GetCustomerGuidAsync(customerOrder.CustomerId, cancellationToken);
                await quickAccessService.WsCartographySetCMSClosestPickUpPointAsync(customerOrder.OrderNumber, customerGuid, customerOrder.CarrierCode, deliveryAddress, maxDistanceSetClosestPickupPoint, customerOrder.CustomerId, cancellationToken);


                Result mapResult = await quickAccessService.WsCartographyGetPickUpPointSelectionAsync(customerOrder.OrderNumber, customerOrder.CustomerId, cancellationToken);
                if (mapResult.IsSuccess)
                {
                    CartographyResult.PickupPointSelectionBusinessResult mapResultData = (CartographyResult.PickupPointSelectionBusinessResult)mapResult.Data!;
                    deliveryAddressEntity.PickupPointNumber = mapResultData!.PickupPointNumber;
                    deliveryAddressEntity.PickupPointName = mapResultData.Name;
                    deliveryAddressEntity.PickupPointAddress1 = mapResultData.Address1;
                    deliveryAddressEntity.PickupPointAddress2 = mapResultData.Address2;
                    deliveryAddressEntity.PickupPointZipCode = mapResultData.PostalCode;
                    deliveryAddressEntity.PickupPointCity = mapResultData.City;
                    Domain.Models.CarrierPlateform.Country country = await GetCountryByCodeAsync(mapResultData.CountryCode);
                    deliveryAddressEntity.PickupPointCountry = country?.Name ?? string.Empty;
                }
            }
            catch
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(
                            ClientErrors.PickupPointAssignmentFailed,
                            cancellationToken
                        );

            }
            return deliveryAddressEntity;
        }
        #endregion

        #region GetCountryByCodeAsync
        private async Task<Domain.Models.CarrierPlateform.Country> GetCountryByCodeAsync(string countryCode)
        {
            Domain.Models.CarrierPlateform.Country? countryResult = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.Country>()
                .FirstOrDefaultAsync(x => x.Code == countryCode);
            return countryResult!;
        }
        #endregion

        #region GetPickupPointAddressInformationsAsync
        private async Task<DeliveryAddressResult> GetPickupPointAddressInformationsAsync(string carrierCode, string countryCode, string pickupNumber, int customerId, CancellationToken cancellationToken = default)
        {
            DeliveryAddressResult pickupPointAddress = new DeliveryAddressResult { PickupPointNumber = pickupNumber };
            Result pickupPointBusinessResult = await quickAccessService.WsShipmentPickupPointAsync(pickupNumber, carrierCode, countryCode, customerId, cancellationToken);
            if (pickupPointBusinessResult.IsSuccess)
            {
                PickupPointBusinessResult pickupPointBusinessData = (PickupPointBusinessResult)pickupPointBusinessResult.Data!;
                pickupPointAddress.PickupPointName = pickupPointBusinessData?.Name!;
                pickupPointAddress.PickupPointAddress1 = pickupPointBusinessData?.Address1!;
                pickupPointAddress.PickupPointAddress2 = pickupPointBusinessData?.Address2!;
                pickupPointAddress.PickupPointZipCode = pickupPointBusinessData?.PostalCode!;
                pickupPointAddress.PickupPointCity = pickupPointBusinessData?.City!;
                pickupPointAddress.PickupPointCountry = pickupPointBusinessData?.Country?.Name!;
            }
            return pickupPointAddress;
        }
        #endregion

        #region ValidateAddressAsync
        private async Task<string> ValidateAddressAsync(string address, bool forbiddenChar, CancellationToken cancellationToken)
        {
            try
            {
                if (!string.IsNullOrEmpty(address))
                {
                    address = address.Replace('\r', ' ')
                                     .Replace('\n', ' ')
                                     .Replace('?', ' ')
                                     .Replace('/', ' ')
                                     .Replace('(', ' ')
                                     .Replace(')', ' ')
                                     .Trim();

                    string forbiddenPattern = forbiddenChar ? @"[?;@<>]" : @"[<>]";

                    if (Regex.IsMatch(address, forbiddenPattern, RegexOptions.IgnoreCase))
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpecialCharacterProhibitted, cancellationToken);
                    }
                }

                return address;
            }
            catch (Exception ex)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[address]", address },
                        { "[errorMessage]", ex.Message }
                    };

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.GeneralAddressError,
                    errorParams,
                    cancellationToken
                );
            }
        }
        #endregion

        #region IsEuropeanCountryCodeAsync
        public async Task<int> IsEuropeanCountryCodeAsync(string countryCode, CancellationToken cancellationToken = default)
            => await repository.GetQuery<Country>()
                .Where(c => c.EuropeanUnion == 1 && c.Code == countryCode)
                .Select(c => c.CountryId)
                .FirstOrDefaultAsync(cancellationToken);
        #endregion

        #region CleanPhoneNumberAsync
        private async Task<string> CleanPhoneNumberAsync(bool formatPhone, string phoneNumber, string country, CancellationToken cancellationToken)
        {
            if (phoneNumber == null)
            {
                phoneNumber = "";
            }

            phoneNumber = OrderHelper.ConvertToAnsiAndFormat(phoneNumber);

            if (!string.IsNullOrEmpty(phoneNumber) && formatPhone)
            {
                phoneNumber = phoneNumber.Replace(".", "", StringComparison.Ordinal)
                                         .Replace(" ", "", StringComparison.Ordinal)
                                         .Replace("-", "", StringComparison.Ordinal)
                                         .Replace("?", "", StringComparison.Ordinal)
                                         .Replace("/", "", StringComparison.Ordinal)
                                         .Replace("(0)", "", StringComparison.Ordinal)
                                         .Replace("(", "", StringComparison.Ordinal)
                                         .Replace(")", "", StringComparison.Ordinal)
                                         .Replace("+", "00", StringComparison.Ordinal);

                if (country == "FR" && phoneNumber.StartsWith("33", StringComparison.Ordinal))
                {
                    phoneNumber = "00" + phoneNumber;
                }

                if (country == "FR" && phoneNumber.StartsWith("0033", StringComparison.Ordinal))
                {
                    phoneNumber = string.Concat("0", phoneNumber.Substring(4));
                }

                if (country == "FR" && !Regex.IsMatch(phoneNumber, "^0[1-9][0-9]{8}$", RegexOptions.IgnoreCase))
                {
                    return string.Empty;
                }

                if (!Regex.IsMatch(phoneNumber, "^[0-9]+$", RegexOptions.IgnoreCase))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PhoneNoNotValid, cancellationToken);
                }
            }

            return phoneNumber;
        }
        #endregion

        #region GetCountryInformationAsync
        private async Task<Country?> GetCountryInformationAsync(string code, CancellationToken cancellationToken = default)
            => await repository.GetQuery<Country>()
                            .Where(c => c.Code == code)
                            .FirstOrDefaultAsync(cancellationToken);
        #endregion

        #region IsValidZipCodeAsync
        private async Task<bool> IsValidZipCodeAsync(int countryId, string zipCodeNormalize)
        {
            List<City> cities = await repository.GetQuery<City>()
                 .Where(c => c.CountryId == countryId)
                 .ToListAsync();

            return cities.Any(c =>
                string.Compare(zipCodeNormalize, c.ZipCodeNormalizeStart, StringComparison.Ordinal) >= 0 &&
                string.Compare(zipCodeNormalize, c.ZipCodeNormalizeEnd, StringComparison.Ordinal) <= 0);
        }
        #endregion

        #region GetProvinceCodeAsync
        private async Task<string> GetProvinceCodeAsync(int countryId, string province, CancellationToken cancellationToken = default)
        => await repository.GetQuery<Province>()
                .Where(p => p.CountryId == countryId && (p.Code == province || p.Name == province))
                .Select(p => p.Code)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        #endregion

        #region GetAvailableProductLotsAsync
        private async Task<List<ProductLotResult>> GetAvailableProductLotsAsync(int customerId,
            int productId, CancellationToken cancellationToken = default)
                    => await repository.GetSqlQuery<ProductLotResult>(
                       OrderQueries.SQL_PRODUCTS_LOTS_AVAILABLE_GET,
                       new MySqlParameter("CustomerId", customerId),
                       new MySqlParameter("ProductId", productId)).ToListAsync(cancellationToken);
        #endregion

        #region GetReservedProductLotQuantityAsync
        public async Task<int> GetReservedProductLotQuantityAsync(int customerId, int productLotId, CancellationToken cancellationToken = default)
             => await repository.GetSqlQuery<int>(
                OrderQueries.SQL_PRODUCT_LOT_RESERVED_QUANTITY_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("ProductLotId", productLotId)).FirstOrDefaultAsync(cancellationToken);
        #endregion

        #region GetBundleRetailAsync
        public async Task<List<ProductResult>> GetBundleRetailAsync(int customerId, string code, CancellationToken cancellationToken = default)
           => await repository.GetSqlQuery<ProductResult>(
                OrderQueries.SQL_BUNDLE_RETAIL_GET,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("Code", code)).ToListAsync(cancellationToken);
        #endregion

        #region GetLineResultAsync
        public async Task<OrderLineResult?> GetLineResultAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            var productEntity = await returnService.ToolsGetProductRetailAsync(customerId, productCode, cancellationToken);
            if (productEntity is null)
                return null;

            return new OrderLineResult
            {
                Code = productEntity.ProductCode,
                Label = productEntity.Title,
                UnitPriceTTC = productEntity.UnitPriceTTC,
                WeeeAmount = productEntity.WeeeAmount,
                CodeTVA = productEntity.CodeTVA
            };
        }
        #endregion

        #region CreateOrderParametersAsync
        private async Task CreateOrderParametersAsync(int customerId, CreateOrderCommand customerOrder, CancellationToken cancellationToken)
        {
            if (customerOrder.Parameters == null || customerOrder.Parameters.Count == 0)
                return;

            List<OrderParameter> orderParameters = customerOrder.Parameters.Select(p => new OrderParameter
            {
                CustomerId = customerId,
                OrderNumber = customerOrder.OrderNumber,
                ParameterName = p.Key,
                ParameterValue = p.Value
            }).ToList();
            await repository.AddRangeAsync(orderParameters, cancellationToken: cancellationToken);

            List<string> orderNumbers = orderParameters
                                        .Where(p => p.CustomerId.HasValue && !string.IsNullOrEmpty(p.OrderNumber) &&
                                         p.ParameterName == AppConsts.OrderConsts.DOCUMENT_INSTRUCTION && p.ParameterValue == "1")
                                        .Select(p => p.OrderNumber!)
                                        .Distinct()
                                        .ToList();

            await MarkOrderAsHavingDocumentInstructionAsync(customerId, orderNumbers, cancellationToken);

            //foreach (OrderParameter parameter in orderParameters)
            //{
            //    await ManageSpecialOrderParametersAsync(parameter);
            //}
        }
        #endregion

        #region MarkOrderAsHavingDocumentInstructionAsync
        private async Task MarkOrderAsHavingDocumentInstructionAsync(int customerId, IReadOnlyList<string> orderNumbers, CancellationToken cancellationToken = default)
             => await repository.GetQuery<Order>()
               .Where(o => o.CustomerId == customerId &&
                           orderNumbers.Contains(o.OrderNumber) &&
                           o.InstructionDocumentsBlocking == 0)
               .ExecuteUpdateAsync(setters => setters.SetProperty(o => o.InstructionDocumentsBlocking, 1), cancellationToken);
        #endregion

        #region CreateDeliveryAddressAsync
        public async Task<int> CreateDeliveryAddressAsync(CreateOrderCommand customerOrder)
        {
            DeliveryAddress deliveryAddress = new DeliveryAddress
            {
                CustomerId = customerOrder.CustomerId,
                CustomerNumber = customerOrder.FinalCustomerNumber,
                OrderNumber = customerOrder.OrderNumber,
                Address1 = customerOrder.DeliveryAddress.Address1,
                City = customerOrder.DeliveryAddress.City,
                ZipCode = customerOrder.DeliveryAddress.ZipCode,
                LastName = customerOrder.DeliveryAddress.LastName,
                FirstName = customerOrder.DeliveryAddress.FirstName,
                Address2 = customerOrder.DeliveryAddress.Address2,
                Address3 = customerOrder.DeliveryAddress.Address3,
                Country = customerOrder.DeliveryAddress.Country,
                Phone1 = customerOrder.DeliveryAddress.Phone1,
                Phone2 = customerOrder.DeliveryAddress.Phone2,
                Phone3 = customerOrder.DeliveryAddress.Phone3,
                Email = customerOrder.DeliveryAddress.Email,
                CorporateName = customerOrder.DeliveryAddress.CorporateName,
                DoorEntryCode = customerOrder.DeliveryAddress.DoorEntryCode,
                Stairwell = customerOrder.DeliveryAddress.Stairwell,
                Floor = customerOrder.DeliveryAddress.Floor,
                Comments = customerOrder.DeliveryAddress.Comments,
                Province = customerOrder.DeliveryAddress.Province,
                FlagCompany = (char)customerOrder.DeliveryAddress.FlagCompany,
                MobilePhone = customerOrder.DeliveryAddress.MobilePhone,
                IdentityCardNumber = customerOrder.DeliveryAddress.IdentityCardNumber,
                Siret = customerOrder.DeliveryAddress.Siret,
                PickupPointNumber = customerOrder.DeliveryAddress.PickupPointNumber,
                PickupPointAddress1 = customerOrder.DeliveryAddress.PickupPointAddress1,
                PickupPointAddress2 = customerOrder.DeliveryAddress.PickupPointAddress2,
                PickupPointZipCode = customerOrder.DeliveryAddress.PickupPointZipCode,
                PickupPointCity = customerOrder.DeliveryAddress.PickupPointCity,
                PickupPointCountry = customerOrder.DeliveryAddress.PickupPointCountry,
                PickupPointName = customerOrder.DeliveryAddress.PickupPointName
            };

            await repository.AddAsync(deliveryAddress);

            return deliveryAddress.DeliveryAddressId;
        }
        #endregion

        #region CreateInvoiceAddressAsync
        private async Task<int> CreateInvoiceAddressAsync(CreateOrderCommand customerOrder)
        {
            BillingAddress invoiceAddress = new BillingAddress
            {
                CustomerId = customerOrder.CustomerId,
                CustomerNumber = customerOrder.FinalCustomerNumber,
                OrderNumber = customerOrder.OrderNumber,
                Address1 = customerOrder.BillingAddress.Address1,
                City = customerOrder.BillingAddress.City,
                ZipCode = customerOrder.BillingAddress.ZipCode,
                LastName = customerOrder.BillingAddress.LastName,
                FirstName = customerOrder.BillingAddress.FirstName,
                Address2 = customerOrder.BillingAddress.Address2,
                Address3 = customerOrder.BillingAddress.Address3,
                Country = customerOrder.BillingAddress.Country,
                Phone1 = customerOrder.BillingAddress.Phone1,
                Phone2 = customerOrder.BillingAddress.Phone2,
                Phone3 = customerOrder.BillingAddress.Phone3,
                Email = customerOrder.BillingAddress.Email,
                CorporateName = customerOrder.BillingAddress.CorporateName,
                Province = customerOrder.BillingAddress.Province,
                MobilePhone = customerOrder.BillingAddress.MobilePhone
            };

            await repository.AddAsync(invoiceAddress);

            return invoiceAddress.BillingAddressId;
        }
        #endregion

        #region ExistCustomerOrderAsync
        public async Task<bool> ExistCustomerOrderAsync(int customerId, string orderNumber, bool readUncommitted = false, CancellationToken cancellationToken = default)
        {
            string? stateCode = await repository.GetQuery<Order>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .Select(x => x.StateCode)
                .FirstOrDefaultAsync(cancellationToken);

            return !string.IsNullOrEmpty(stateCode);
        }
        #endregion

        #region CreateOrderDbAsync
        public async Task<int> CreateOrderDbAsync(CreateOrderCommand customerOrder)
        {
            Order order = new Order
            {
                CustomerId = customerOrder.CustomerId,
                OrderNumber = customerOrder.OrderNumber?.Trim() ?? string.Empty,
                IndexDelivery = customerOrder.DeliveryAddress.DeliveryAddressId,
                IndexBill = customerOrder.BillingAddress.BillingAddressId,
                CustomerNumber = customerOrder.FinalCustomerNumber,
                ExternalNumber = customerOrder.ExternalNumber,
                Company = customerOrder.CustomerCode,
                TotalItems = customerOrder.BillingAttribute.TotalItems,
                TotalItemsHT = customerOrder.BillingAttribute.TotalItemsHT,
                TotalItemsDiscount = customerOrder.BillingAttribute.TotalItemsDiscount,
                TotalItemsDiscountHT = customerOrder.BillingAttribute.TotalItemsDiscountHT,
                Discount = customerOrder.BillingAttribute.Discount,
                DiscountHT = customerOrder.BillingAttribute.DiscountHT,
                DiscountTaxRate = customerOrder.BillingAttribute.DiscountTaxRate ?? 0,
                CarrierCode = customerOrder.CarrierCode,
                ShipmentPrice = customerOrder.BillingAttribute.ShipmentPrice,
                ShipmentPriceHT = customerOrder.BillingAttribute.ShipmentPriceHT,
                ShipmentPriceTaxRate = customerOrder.BillingAttribute.ShipmentPriceTaxRate ?? 0,
                CarrierTvaCode = string.IsNullOrEmpty(customerOrder.BillingAttribute.CarrierTvaCode)
                 ? 0
                 : Convert.ToInt32(customerOrder.BillingAttribute.CarrierTvaCode, CultureInfo.InvariantCulture),
                TotalOrder = customerOrder.BillingAttribute.TotalOrder,
                TotalOrderHT = customerOrder.BillingAttribute.TotalOrderHT,
                Currency = customerOrder.BillingAttribute.Currency,
                LockCode = customerOrder.LockCode.ToString(CultureInfo.InvariantCulture),
                CustomerBillNumber = customerOrder.BillingAttribute.CustomerBillNumber,
                StateCode = customerOrder.StateCode,
                BillType = string.IsNullOrEmpty(customerOrder.BillingAttribute.BillType) ? '0' : customerOrder.BillingAttribute.BillType[0],
                BrandCode = customerOrder.BrandCode,
                Language = customerOrder.Language,
                DiscountTvaCode = customerOrder.BillingAttribute.DiscountTvaCode,
                OrderNumberMother = customerOrder.OrderNumberMother ?? string.Empty,
                TotalWeee = customerOrder.BillingAttribute.TotalWeee,
                ServiceCode = customerOrder.ServiceCode,
                Gauge = customerOrder.Gauge,
                CodAmount = customerOrder.BillingAttribute.CodAmount,
                GaugeUnit = customerOrder.GaugeUnit,
                GiftFlag = customerOrder.GiftFlag == 0 ? '0' : '1',
                MsgGift = customerOrder.GiftMessage,
                InsuranceValue = customerOrder.DeliveryAddress.InsuranceValue,
                GiftPackagingInstructionId = customerOrder.GiftPackageType,
                PackagingInstructionId = customerOrder.PackagingInstructionId,
                ShippingBillTypeCode = customerOrder.BillingAttribute.DdpFlag,
                OrderNature = string.IsNullOrEmpty(customerOrder.Nature) ? '0' : customerOrder.Nature[0],
                AuthenticationUserId = customerOrder.AuthenticationUserId,
                OrderDate = customerOrder.OrderDate,
                AppointmentDate = customerOrder.AppointmentDate,
                PreparationDate = customerOrder.PreparationDate,
                DangerousGoods = customerOrder.DangerousGoods,
                Priority = customerOrder.Priority,
                CarrierOptionCode = customerOrder.CarrierOptionCode,
                Comment = customerOrder.Comment,
                OriginCode = customerOrder.OrigineCode,
                PlanningBlocked = (short)customerOrder.PlanningBlocked,
                RunLogisticDate = customerOrder.RunLogisticDate ?? DateTime.Now,
                RunLogisticPriority = (short)(customerOrder.RunLogisticPriority ?? 0),
                SaleCode = customerOrder.SaleCode,
                OrderGroupId = string.IsNullOrEmpty(customerOrder.OrderGroupId) ? null : int.Parse(customerOrder.OrderGroupId, CultureInfo.InvariantCulture),
                MonitorState = customerOrder.MonitorState
            };

            await repository.AddAsync(order);

            return order.OrderId;
        }
        #endregion

        #region GetOrderIdByNumberAsync
        private async Task<int> GetOrderIdByNumberAsync(int customerId,
            string orderNumber, CancellationToken cancellationToken = default)
        {
            int orderId = await repository.GetQuery<Order>()
                    .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                    .Select(x => x.OrderId)
                    .FirstOrDefaultAsync(cancellationToken);
            return orderId;
        }
        #endregion

        #region CreateOrRecoverTokenAuthIfPlanningBlockedAsync
        public async Task CreateOrRecoverTokenAuthIfPlanningBlockedAsync(int customerId, CreateOrderCommand customerOrder, CancellationToken cancellationToken = default)
        {
            if (!await orderCarrierService.IsCarrierPlanningBlockedAsync(customerOrder.CarrierCode, cancellationToken))
                return;

            bool createShortLink = customerOrder.Parameters == null ||
                                   !customerOrder.Parameters.Any(x => x.Key == AppConsts.OrderConsts.SHIPPINGCALENDAR_URL);

            // Load Customer from repository
            Customer? customer = await repository.GetQuery<Customer>()
                .Where(c => c.CustomerId == customerId)
                .Select(c => new Customer
                {
                    CustomerId = c.CustomerId,
                    Guid = c.Guid,
                    Type = c.Type,
                    Code = c.Code,
                    RelationshipSmsSender = c.RelationshipSmsSender
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (customer == null)
                return;

            string? tokenAuthorizer = await repository.GetQuery<Token>()
                                .Where(t => t.TokenTypeId == (int)TokenType.CarrierPlanning
                                && t.CustomerId == customerId
                                            && t.ParameterValue == customerOrder.OrderNumber)
                                .Select(t => t.TokenValue)
                                .FirstOrDefaultAsync(cancellationToken);


            if (string.IsNullOrEmpty(tokenAuthorizer) || !string.IsNullOrEmpty(tokenAuthorizer) && createShortLink)
            {
                string parameter = await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.OrderConsts.MAX_TOKEN_AUTH_DAYS,
                    cancellationToken);

                int maxTokenAuthDays = int.Parse(parameter ?? "0", CultureInfo.InvariantCulture);

                if (string.IsNullOrEmpty(tokenAuthorizer))
                {
                    try
                    {
                        Token token = new Token
                        {
                            TokenTypeId = (int)TokenType.CarrierPlanning,
                            CustomerId = customerId,
                            ParameterValue = customerOrder.OrderNumber,
                            TokenValue = Guid.NewGuid().ToString(),
                            CreatedDate = DateTime.Now,
                            ExpiryDate = DateTime.Now.AddDays(maxTokenAuthDays)
                        };

                        await repository.AddAsync(token, cancellationToken: cancellationToken); // persist the token

                        tokenAuthorizer = token.TokenValue;
                    }
                    catch (Exception ex)
                    {
                        Dictionary<string, string> errorParams = new Dictionary<string, string>
                        {
                            { "[errorMessage]", ex.Message }
                        };

                        throw await customExceptionService.ThrowCustomExceptionAsync(
                            ClientErrors.TokenInsertError,
                            errorParams,
                            cancellationToken
                        );

                    }
                }

                if (customer.Type == 1)
                {
                    string shippingCalendarUrl = await CreateCarrierPlanningShortLinkAsync(customerId, tokenAuthorizer);

                    if (!string.IsNullOrEmpty(shippingCalendarUrl))
                    {
                        await AddShippingCalendarUrlToOrderParameterAsync(customerId, customerOrder.OrderNumber, '1', "shippingCalendar_url", shippingCalendarUrl);
                    }
                    else
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(
                            ClientErrors.CourierPlanningShortLinkCreationFailed,
                            cancellationToken
                        );
                    }
                }
            }
        }
        #endregion

        #region CreateCarrierPlanningShortLinkAsync
        private async Task<string> CreateCarrierPlanningShortLinkAsync(int customerId, string tokenAuthorizer)
        {
            ShippingCalendarResult shippingCalendarEntity = new ShippingCalendarResult();
            shippingCalendarEntity.TokenAuth = tokenAuthorizer;
            shippingCalendarEntity.CustomerId = customerId;
            string code = await CallApiExternalCreateShortLinkCodeAsync(shippingCalendarEntity);
            string shippingCalendarUrl = $"{configuration["SoapBaseUrls:WsShippingCalendarUrl"]}/{code}";
            return shippingCalendarUrl;
        }
        #endregion

        #region CallApiExternalCreateShortLinkCodeAsync
        private async Task<string> CallApiExternalCreateShortLinkCodeAsync(ShippingCalendarResult shippingCalendarResult)
        {
            Refit.ApiResponse<string> response = await wsShippingCalendarExternalApiService.CreateShortPlanningUrl(shippingCalendarResult);
            if (!response.IsSuccessStatusCode)
            {
                ApiErrorResponse? error = JsonSerializer.Deserialize<ApiErrorResponse>(response?.Error?.Content!);
                throw await customExceptionService.ThrowCustomExceptionAsync(new Error("500", error?.ExceptionMessage ?? string.Empty, (int)HttpStatusCode.InternalServerError), default);
            }

            return response.Content!;
        }
        #endregion 

        #region AddShippingCalendarUrlToOrderParameterAsync
        private async Task AddShippingCalendarUrlToOrderParameterAsync(int customerId, string orderNumber, char parameterGroup, string parameterName, string parameterValue)
        {
            var calendarOrderParams = new OrderParameter
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                ParameterGroup = parameterGroup.ToString(),
                ParameterName = parameterName,
                ParameterValue = parameterValue
            };
            await repository.AddAsync(calendarOrderParams);
        }
        #endregion

        #region UpdateOrderAsync
        public async Task<bool> UpdateOrderAsync(UpdateOrderCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string serializedResult = quickAccessService.SerializeResult(command);
            try
            {
                return await repository.ExecuteInTransactionAsync(async () =>
                {
                    bool stockManagment = await customerParameterService.IsModeGestionStockAsync(customerId, cancellationToken);

                    await UpdateCustomerOrderAsync(customerId, command, userName, false, stockManagment, true, cancellationToken);

                    await CreateLogAsync(customerId, 0, 1, command.OrderNumber, 0, "", serializedResult, userName, cancellationToken);
                    return true;
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                if (command.Lines != null)
                {
                    foreach (OrderLineResult lineEntity in command.Lines)
                    {
                        lineEntity.Quantity = lineEntity.OriginalQuantity;
                        lineEntity.BundleQuantity = lineEntity.OriginalBundleQuantity;
                    }
                }
                await CreateLogAsync(customerId, 0, 1, command.OrderNumber, 1, ex.Message, serializedResult, userName, cancellationToken);
                throw ex;
            }
        }
        #endregion 

        #region UpdateCustomerOrderAsync
        public async Task<bool> UpdateCustomerOrderAsync(int customerId, UpdateOrderCommand customerOrder, string login, bool csvOrderType, bool stockManagment, bool userInterface, CancellationToken cancellationToken)
        {
            customerOrder.StateCode = await GetOrderStateAsync(customerId, customerOrder.OrderNumber, cancellationToken);
            RecordLock? recordLockEntity = await toolsService.GetLockRecordAsync(customerId, "Rafale", string.Empty, login, cancellationToken);

            if (string.IsNullOrEmpty(customerOrder?.StateCode))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CommandNotExsist, cancellationToken);
            }

            if (customerOrder.StateCode != "10" && customerOrder.StateCode != "116" && customerOrder.StateCode != "101")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CommandModificationNotAllow, cancellationToken);
            }
            if (recordLockEntity != null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ImpossibleToModify, cancellationToken);
            }
            if (!string.IsNullOrEmpty(customerOrder.DeliveryAddress.Comments))
            {
                customerOrder.DeliveryAddress.Comments = Regex.Replace(customerOrder.DeliveryAddress.Comments, @"\p{Cs}", "");
            }
            await PrepareOrderAsync(customerId, customerOrder, false, stockManagment, userInterface, false, cancellationToken: cancellationToken);

            if (stockManagment && customerOrder.StateCode == "101")
            {
                await orderCarrierService.UpdateOrderCarrierAsync(customerId, customerOrder.OrderNumber, customerOrder.CarrierCode, customerOrder.Gauge, cancellationToken);
                await UpdateDeliveryAddressAsync(customerOrder, cancellationToken);
                await UpdateBillingAddressAsync(customerOrder, cancellationToken);
            }
            else
            {
                await UpdateOrderDbAsync(customerOrder, cancellationToken);
                await quickAccessService.UpdateOrderStateAsync(customerId, customerOrder.OrderNumber, customerOrder.StateCode, cancellationToken);
                await UpdateDeliveryAddressAsync(customerOrder, cancellationToken);
                await UpdateBillingAddressAsync(customerOrder, cancellationToken);
                if (stockManagment)
                {
                    List<OrderLineResult> orderLines = await orderSharedService.GetOrderLinesAsync(new GetOrderLinesQuery { OrderNumber = customerOrder.OrderNumber }, cancellationToken);
                    foreach (OrderLineResult orderLine in orderLines)
                    {
                        await RetreiveReservedQuantityAsync(customerId, orderLine.Code, orderLine.ReservedQuantity, cancellationToken);
                    }

                    foreach (OrderLineResult lineEntity in customerOrder.Lines)
                    {
                        lineEntity.ReservedQuantity = 0;
                    }
                }
                await DeleteOrderLineAsync(customerId, customerOrder.OrderNumber, cancellationToken);
                customerOrder.OrderId = await GetOrderIdByNumberAsync(customerOrder.CustomerId, customerOrder.OrderNumber, cancellationToken);

                await DeleteOrderParameterAsync(customerOrder, customerId, cancellationToken);
                await CreateOrderParametersAsync(customerId, customerOrder, cancellationToken);
                if (customerOrder.Lines != null)
                {
                    foreach (OrderLineResult line in customerOrder.Lines)
                    {
                        int orderLineId = await CreateOrderLineAsync(customerOrder, line, cancellationToken);

                        if (line.OrderlineComplements != null && line.OrderlineComplements.Any())
                        {
                            List<OrderLineComplement> orderlineComplements = line.OrderlineComplements.Select(c => new OrderLineComplement
                            {
                                OrderLineId = orderLineId,
                            }).ToList();
                            await repository.AddRangeAsync(orderlineComplements, cancellationToken: cancellationToken);
                        }

                        if (line.OrderLineLotResult != null && line.OrderLineLotResult.Any(x => x.Quantity > 0))
                        {
                            List<OrderLineLot> orderlineLots = line.OrderLineLotResult
                                .Where(x => x.Quantity > 0)
                                .Select(l => new OrderLineLot
                                {
                                    OrderlineId = orderLineId,
                                    ProductLotId = l.ProductLotId,
                                    Quantity = l.Quantity
                                }).ToList();

                            await repository.AddRangeAsync(orderlineLots, cancellationToken: cancellationToken);
                        }
                    }
                }
                customerOrder.Lines = await orderSharedService.GetOrderLinesAsync(new GetOrderLinesQuery { OrderNumber = customerOrder.OrderNumber });
                await CreateOrRecoverTokenAuthIfPlanningBlockedAsync(customerId, customerOrder, cancellationToken);

            }
            return true;
        }
        #endregion

        #region GetOrderStateAsync
        public async Task<string> GetOrderStateAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string? stateCode = await repository.GetQuery<Order>()
                .Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber)
                .Select(o => o.StateCode)
                .FirstOrDefaultAsync(cancellationToken);

            return stateCode ?? string.Empty;
        }
        #endregion

        #region UpdateDeliveryAddressAsync
        private async Task<bool> UpdateDeliveryAddressAsync(UpdateOrderCommand customerOrder, CancellationToken cancellationToken)
        {
            int affectedRows = await repository.GetQuery<DeliveryAddress>()
                .Where(da => da.CustomerId == customerOrder.CustomerId
                          && da.OrderNumber == customerOrder.OrderNumber)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(da => da.Address1, da => customerOrder.DeliveryAddress.Address1)
                    .SetProperty(da => da.Address2, da => customerOrder.DeliveryAddress.Address2)
                    .SetProperty(da => da.Address3, da => customerOrder.DeliveryAddress.Address3)
                    .SetProperty(da => da.CorporateName, da => customerOrder.DeliveryAddress.CorporateName)
                    .SetProperty(da => da.City, da => customerOrder.DeliveryAddress.City)
                    .SetProperty(da => da.Email, da => customerOrder.DeliveryAddress.Email)
                    .SetProperty(da => da.FirstName, da => customerOrder.DeliveryAddress.FirstName)
                    .SetProperty(da => da.LastName, da => customerOrder.DeliveryAddress.LastName)
                    .SetProperty(da => da.MobilePhone, da => customerOrder.DeliveryAddress.MobilePhone)
                    .SetProperty(da => da.Phone1, da => customerOrder.DeliveryAddress.Phone1)
                    .SetProperty(da => da.ZipCode, da => customerOrder.DeliveryAddress.ZipCode)
                    .SetProperty(da => da.Country, da => customerOrder.DeliveryAddress.Country)
                    .SetProperty(da => da.Province, da => customerOrder.DeliveryAddress.Province)
                    .SetProperty(da => da.Comments, da => customerOrder.DeliveryAddress.Comments)
                    .SetProperty(da => da.IdentityCardNumber, da => customerOrder.DeliveryAddress.IdentityCardNumber)
                    .SetProperty(da => da.Siret, da => customerOrder.DeliveryAddress.Siret)
                    .SetProperty(da => da.PickupPointNumber, da => customerOrder.DeliveryAddress.PickupPointNumber)
                    .SetProperty(da => da.PickupPointAddress1, da => customerOrder.DeliveryAddress.PickupPointAddress1)
                    .SetProperty(da => da.PickupPointAddress2, da => customerOrder.DeliveryAddress.PickupPointAddress2)
                    .SetProperty(da => da.PickupPointZipCode, da => customerOrder.DeliveryAddress.PickupPointZipCode)
                    .SetProperty(da => da.PickupPointCity, da => customerOrder.DeliveryAddress.PickupPointCity)
                    .SetProperty(da => da.PickupPointCountry, da => customerOrder.DeliveryAddress.PickupPointCountry)
                    .SetProperty(da => da.PickupPointName, da => customerOrder.DeliveryAddress.PickupPointName),
                    cancellationToken);

            if (affectedRows == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DeliveryAddressNotFound, cancellationToken);

            return true;
        }
        #endregion

        #region UpdateBillingAddressAsync
        private async Task UpdateBillingAddressAsync(UpdateOrderCommand customerOrder, CancellationToken cancellationToken)
        {
            int affectedRows = await repository.GetQuery<BillingAddress>()
                .Where(ba => ba.CustomerId == customerOrder.CustomerId
                          && ba.OrderNumber == customerOrder.OrderNumber)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(ba => ba.Address1, ba => customerOrder.BillingAddress.Address1)
                    .SetProperty(ba => ba.Address2, ba => customerOrder.BillingAddress.Address2)
                    .SetProperty(ba => ba.Address3, ba => customerOrder.BillingAddress.Address3)
                    .SetProperty(ba => ba.CorporateName, ba => customerOrder.BillingAddress.CorporateName)
                    .SetProperty(ba => ba.City, ba => customerOrder.BillingAddress.City)
                    .SetProperty(ba => ba.Email, ba => customerOrder.BillingAddress.Email)
                    .SetProperty(ba => ba.FirstName, ba => customerOrder.BillingAddress.FirstName)
                    .SetProperty(ba => ba.LastName, ba => customerOrder.BillingAddress.LastName)
                    .SetProperty(ba => ba.MobilePhone, ba => customerOrder.BillingAddress.MobilePhone)
                    .SetProperty(ba => ba.Phone1, ba => customerOrder.BillingAddress.Phone1)
                    .SetProperty(ba => ba.ZipCode, ba => customerOrder.BillingAddress.ZipCode)
                    .SetProperty(ba => ba.Country, ba => customerOrder.BillingAddress.Country)
                    .SetProperty(ba => ba.Province, ba => customerOrder.BillingAddress.Province),
                    cancellationToken);

            if (affectedRows == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[customerId]", customerOrder.CustomerId.ToString(CultureInfo.InvariantCulture) },
                    { "[orderNumber]", customerOrder.OrderNumber }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.BillingAddressNotFound,
                    errorParams,
                    cancellationToken
                );
            }
        }
        #endregion

        #region UpdateOrderDbAsync
        private async Task<Result> UpdateOrderDbAsync(UpdateOrderCommand customerOrder, CancellationToken cancellationToken)
        {
            int affectedRows = await repository.GetQuery<Order>()
                .Where(o => o.CustomerId == customerOrder.CustomerId
                         && o.OrderNumber == customerOrder.OrderNumber)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(o => o.Comment, o => customerOrder.Comment)
                    .SetProperty(o => o.ExternalNumber, o => customerOrder.ExternalNumber)
                    .SetProperty(o => o.CarrierOptionCode, o => customerOrder.CarrierOptionCode)
                    .SetProperty(o => o.PreparationDate, o => customerOrder.PreparationDate)
                    .SetProperty(o => o.AppointmentDate, o => customerOrder.AppointmentDate)
                    .SetProperty(o => o.Priority, o => customerOrder.Priority)
                    .SetProperty(o => o.DangerousGoods, o => customerOrder.DangerousGoods)
                    .SetProperty(o => o.OrderNature, o => char.Parse(customerOrder.Nature))
                    .SetProperty(o => o.ShippingBillTypeCode, o => customerOrder.ShippingBillTypeCode)
                    .SetProperty(o => o.PackagingInstructionId, o => customerOrder.PackagingInstructionId)
                    .SetProperty(o => o.GiftPackagingInstructionId, o => customerOrder.GiftPackageType)
                    .SetProperty(o => o.MsgBusiness, o => customerOrder.CommercialMessage)
                    .SetProperty(o => o.CustomerNumber, o => customerOrder.FinalCustomerNumber)
                    .SetProperty(o => o.TotalItems, o => customerOrder.BillingAttribute.TotalItems)
                    .SetProperty(o => o.TotalItemsHT, o => customerOrder.BillingAttribute.TotalItemsHT)
                    .SetProperty(o => o.TotalItemsDiscount, o => customerOrder.BillingAttribute.TotalItemsDiscount)
                    .SetProperty(o => o.TotalItemsDiscountHT, o => customerOrder.BillingAttribute.TotalItemsDiscountHT)
                    .SetProperty(o => o.Discount, o => customerOrder.BillingAttribute.Discount)
                    .SetProperty(o => o.DiscountHT, o => customerOrder.BillingAttribute.DiscountHT)
                    .SetProperty(o => o.DiscountTaxRate, o => customerOrder.BillingAttribute.DiscountTaxRate!.Value)
                    .SetProperty(o => o.CarrierCode, o => customerOrder.CarrierCode)
                    .SetProperty(o => o.ShipmentPrice, o => customerOrder.BillingAttribute.ShipmentPrice)
                    .SetProperty(o => o.ShipmentPriceHT, o => customerOrder.BillingAttribute.ShipmentPriceHT)
                    .SetProperty(o => o.ShipmentPriceTaxRate, o => customerOrder.BillingAttribute.ShipmentPriceTaxRate!.Value)
                    .SetProperty(o => o.CarrierTvaCode, o => Convert.ToInt32(customerOrder.BillingAttribute.CarrierTvaCode, CultureInfo.InvariantCulture))
                    .SetProperty(o => o.TotalOrder, o => customerOrder.BillingAttribute.TotalOrder)
                    .SetProperty(o => o.TotalOrderHT, o => customerOrder.BillingAttribute.TotalOrderHT)
                    .SetProperty(o => o.Currency, o => customerOrder.BillingAttribute.Currency)
                    .SetProperty(o => o.LockCode, o => customerOrder.LockCode.ToString(CultureInfo.InvariantCulture))
                    .SetProperty(o => o.CustomerBillNumber, o => customerOrder.BillingAttribute.CustomerBillNumber)
                    .SetProperty(o => o.BillType, o => char.Parse(customerOrder.BillingAttribute.BillType))
                    .SetProperty(o => o.BrandCode, o => customerOrder.BrandCode)
                    .SetProperty(o => o.Language, o => customerOrder.Language)
                    .SetProperty(o => o.DiscountTvaCode, o => customerOrder.BillingAttribute.DiscountTvaCode)
                    .SetProperty(o => o.TotalWeee, o => customerOrder.BillingAttribute.TotalWeee)
                    .SetProperty(o => o.ServiceCode, o => customerOrder.ServiceCode)
                    .SetProperty(o => o.Gauge, o => customerOrder.Gauge)
                    .SetProperty(o => o.CodAmount, o => customerOrder.BillingAttribute.CodAmount)
                    .SetProperty(o => o.GaugeUnit, o => customerOrder.GaugeUnit)
                    .SetProperty(o => o.GiftFlag, o => char.Parse(customerOrder.GiftFlag.ToString(CultureInfo.InvariantCulture)))
                    .SetProperty(o => o.MsgGift, o => customerOrder.GiftMessage)
                    .SetProperty(o => o.InsuranceValue, o => customerOrder.DeliveryAddress.InsuranceValue)
                    .SetProperty(o => o.OrderDate, o => customerOrder.OrderDate)
                    .SetProperty(o => o.OrderNumberMother, o => customerOrder.OrderNumberMother)
                    .SetProperty(o => o.RunLogisticDate, o => customerOrder.RunLogisticDate ?? DateTime.UtcNow)
                    .SetProperty(o => o.RunLogisticPriority, o => (short)customerOrder.RunLogisticPriority!)
                    .SetProperty(o => o.SaleCode, o => customerOrder.SaleCode),
                    cancellationToken);

            if (affectedRows == 0)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNotFound, cancellationToken));

            return Result.Success();
        }
        #endregion

        #region RetreiveReservedQuantityAsync
        private async Task<Result> RetreiveReservedQuantityAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            int affectedRows = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        p => p.ReservedQuantity,
                        p => Math.Max(0, (p.ReservedQuantity) - quantity)
                    ),
                    cancellationToken);

            if (affectedRows == 0)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.ProductNotFound, cancellationToken));

            return Result.Success();
        }
        #endregion

        #region DeleteOrderLineAsync
        private async Task DeleteOrderLineAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
              => await repository.GetQuery<OrderLine>()
                .Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber)
                .ExecuteDeleteAsync(cancellationToken);
        #endregion

        #region DeleteOrderParameterAsync
        private async Task DeleteOrderParameterAsync(UpdateOrderCommand customerOrderEntity, int customerId, CancellationToken cancellationToken = default)
        {
            List<OrderParameter> orderParameters = await repository.GetQuery<OrderParameter>()
                .Where(p => p.CustomerId == customerId && p.OrderNumber == customerOrderEntity.OrderNumber)
                .ToListAsync(cancellationToken);

            if (orderParameters.Count == 0)
                return;

            OrderParameter? shippingCalendarParam = orderParameters.FirstOrDefault(p => p.ParameterName == AppConsts.OrderConsts.SHIPPINGCALENDAR_URL);
            if (shippingCalendarParam != null && !string.IsNullOrEmpty(shippingCalendarParam.ParameterValue))
            {
                string[] shortLinkCode = shippingCalendarParam.ParameterValue.Split('/');
                await DeleteCreatedOrderShortLinkFromGlobalToolsAsync(shortLinkCode, customerId, cancellationToken);
            }

            if (customerOrderEntity.Parameters == null)
            {
                customerOrderEntity.Parameters = orderParameters
                    .Select(p => new ParameterResult
                    {
                        Key = p.ParameterName ?? string.Empty,
                        Value = p.ParameterValue!,
                        Group = p.ParameterGroup!
                    })
                    .ToList();
            }

            await repository.RemoveRangeAsync(orderParameters, cancellationToken: cancellationToken);

            if (customerOrderEntity.Parameters?.Count > 0)
            {
                customerOrderEntity.Parameters = customerOrderEntity.Parameters
                    .Where(p => p.Key != AppConsts.OrderConsts.SHIPPINGCALENDAR_URL)
                    .ToList();
            }
        }
        #endregion

        #region DeleteCreatedOrderShortLinkFromGlobalToolsAsync
        private async Task DeleteCreatedOrderShortLinkFromGlobalToolsAsync(string[] shortLinkCode, int customerId, CancellationToken cancellationToken = default)
        {
            if (shortLinkCode == null || shortLinkCode.Length == 0)
                return;

            string code = shortLinkCode[^1]; // Last element (same as shortLinkCode[shortLinkCode.Length - 1])

            await repository.GetQuery<ShortLink>()
                .Where(s => s.CustomerId == customerId && s.Code == code)
                .ExecuteDeleteAsync(cancellationToken);
        }
        #endregion

        #region CreateOrderLineAsync
        private async Task<int> CreateOrderLineAsync(GetOrdersResult customerOrder, OrderLineResult line, CancellationToken cancellationToken = default)
        {
            OrderLine orderLine = new OrderLine
            {
                CustomerId = customerOrder.CustomerId,
                OrderNumber = customerOrder.OrderNumber,
                OrderId = customerOrder.OrderId,
                ProductId = line.ProductId,
                ProductCode = line.Code.Trim(),
                Quantity = line.Quantity,
                InitialQuantity = line.InitialQuantity,
                CurrentQuantity = line.ReservedQuantity,
                BundleQuantity = line.BundleQuantity,
                ProductName = line.Label,
                UnitPriceTTC = line.UnitPriceTTC,
                UnitPriceHT = line.UnitPriceHT,
                DiscountedUnitPriceTTC = line.DiscountedUnitPriceTTC,
                DiscountedUnitPriceHT = line.DiscountedUnitPriceHT,
                CodeTVA = line.CodeTVA,
                OrderNumberMother = customerOrder.OrderNumberMother,
                WeeeAmount = line.WeeeAmount,
                Preparation = line.Preparation,
                BoxPreparation = line.BoxPreparation,
                Instruction = line.Instruction,
                CustomsNomenclature = line.CustomsNomenclature,
                OriginCountry = line.OriginCountry,
                UnitWeight = line.UnitWeight,
                SequentialNumber = line.SequentialNumber,
                TaxRate = line.TvaRate
            };

            await repository.AddAsync(orderLine, cancellationToken: cancellationToken);
            return orderLine.OrderLineId;
        }
        #endregion

        #region CancelOrderAsync
        public async Task<Result> CancelOrderAsync(CancelOrderCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string orderNumber = command.OrderNumber;

            Order? order = await repository.GetQuery<Order>().Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber)
                .FirstOrDefaultAsync(cancellationToken);

            if (order == null)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNotFound, cancellationToken));

            // Fetch authentication user
            UserInfoResult? authUser = await globalCustomerService.GetCurrentUserAsync(cancellationToken);

            if (authUser == null)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.AuthenticatedUserNotFound, cancellationToken));

            // Fetch user-brand relations
            List<int> userBrands = await repository.GetQuery<AuthenticationUserBrand>()
                .Where(ub => ub.AuthenticationUserId == authUser.AuthenticationUserId)
                .Select(ub => ub.BrandId)
                .ToListAsync(cancellationToken: cancellationToken);


            // Fetch brand info
            Brand? brand = await repository.GetQuery<Brand>()
                .Where(b => b.CustomerId == customerId && b.Code == order.BrandCode)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            if (brand == null)
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.BrandNotFound, cancellationToken));

            // Check authorization
            if (!userBrands.Contains(brand.BrandId))
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.UserNotAuthorizedToCancelPackages, cancellationToken));

            RecordLock? recordLockEntity = await toolsService.GetLockRecordAsync(customerId, "Rafale", string.Empty, cancellationToken: cancellationToken);
            if (recordLockEntity != null)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.BurstInProgressCannotCancelOrder, cancellationToken));
            }

            if (await customerParameterService.IsModeGestionStockAsync(customerId, cancellationToken))
            {
                if (order.StateCode != "10" && order.StateCode != "116")
                {
                    return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CanNotCancelInItsCurrentState, cancellationToken));
                }
                List<OrderLineResult> orderLines = await returnService.GetOrderRetailsAsync(customerId, orderNumber, cancellationToken);

                foreach (OrderLineResult orderLine in orderLines)
                {
                    await RetreiveReservedQuantityAsync(customerId, orderLine.Code, orderLine.ReservedQuantity, cancellationToken);
                    await CreateStockMovementAsync(customerId, orderLine.Code, cancellationToken);
                }

                await ResetOrderLineReservedQuantityAsync(customerId, orderNumber, true, cancellationToken);
            }
            else if (order.StateCode != "101")
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.CannotCancelOrderDueToState, cancellationToken));
            }

            await repository.GetQuery<OrderSerialNumber>()
                .Where(osn => osn.CustomerId == customerId && osn.OrderNumber == orderNumber)
                .ExecuteDeleteAsync(cancellationToken);

            order.StateCode = "95";
            await repository.UpdateAsync(order, cancellationToken: cancellationToken);
            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = orderNumber, EventCode = "20", Comment = "", OrderState = "95", LockCode = "0" }, true, cancellationToken);
            return Result.Success();
        }
        #endregion

        #region Litige methods

        #region GetNatureLitigeAsync
        public async Task<GetNatureLitigeResult> GetNatureLitigeAsync(GetNatureLitigeQuery query, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;

            var natureLitiges = await repository.GetQuery<ClaimNature>().Where(x => x.TreatmentCode != "0").ToListAsync(cancellationToken);

            List<ClaimRecipient> claimreceipts = await repository.GetQuery<ClaimRecipient>().ToListAsync(cancellationToken);

            List<ClaimRecipient> recipients = claimreceipts
                .Where(x => x.CustomerId == customerId && x.BrandId == query.BrandId)
                .OrderBy(x => x.Label)
                .ToList();

            if (recipients.Count == 0)
            {
                recipients = claimreceipts
                    .Where(x => x.CustomerId == customerId && x.BrandId == null)
                    .OrderBy(x => x.Label)
                    .ToList();
            }

            if (recipients.Count == 0)
            {
                recipients = claimreceipts
                    .Where(x => x.CustomerId == null)
                    .OrderBy(x => x.Label)
                    .ToList();
            }

            List<int> addedCategories = new List<int>();
            List<CategoriesResult> categories = new List<CategoriesResult>();

            List<ClaimNature> filteredNatureLitiges = natureLitiges
                .Where(x => x.CustomerId == customerId)
                .ToList();

            if (filteredNatureLitiges.Count > 0)
            {
                var categoriesHash = filteredNatureLitiges
                   .Where(n => n.ClaimTypeId.HasValue)
                   .Select(n => n.ClaimTypeId!.Value)
                   .ToHashSet();

                var ordertypes = await repository.GetQuery<ClaimType>()
                    .OrderBy(x => x.ClaimTypeId)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                categories.AddRange(
                            ordertypes
                            .Where(type => categoriesHash.Contains(type.ClaimTypeId) &&
                                           !addedCategories.Contains(type.ClaimTypeId))
                            .Select(type => new CategoriesResult
                            {
                                Text = type.Label,
                                Id = type.ClaimTypeId
                            })
                 );
            }

            return new GetNatureLitigeResult
            {
                TypeLitiges = natureLitiges,
                Categories = categories,
                ClaimDestinatiom = recipients.Select(x => new ClaimDestinationResult
                {
                    Text = x.Label,
                    Id = x.ClaimRecipientId.ToString(CultureInfo.InvariantCulture)
                }).ToList()
            };
        }
        #endregion

        #region CreateLitigeAsync
        public async Task<Result> CreateLitigeAsync(CreateLitigeCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string userEmail = userContext.Email;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            if (command.ClaimRecipientId == 0)
            {
                command.ClaimRecipientId = await repository.GetQuery<ClaimRecipient>().Where(x => x.CustomerId == null).Select(x => x.ClaimRecipientId).FirstOrDefaultAsync(cancellationToken);
            }

            if (await ExistClaimOpenedAsync(customerId, command.OrderNumber, cancellationToken))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.AlreadyClaimOngoingForthisOrder, cancellationToken));
            }
            string orderState = await GetOrderStateAsync(customerId, command.OrderNumber, cancellationToken);
            int litigeNumber = await AddLitigeAsync(customerId, command.OrderNumber, command.TypeLitige, command.Comment, userName, command.ClaimRecipientId, command.ExternalReference);
            string? email = await repository.GetQuery<ClaimRecipient>().Where(x => x.ClaimRecipientId == command.ClaimRecipientId).Select(x => x.Email).FirstOrDefaultAsync(cancellationToken);
            await CreateLitigeEventAsync(customerId, litigeNumber, "0", userName, command.Comment, orderState, email, cancellationToken);

            int? claimCustomerId = await repository.GetQuery<ClaimNature>().Where(x => x.Code == command.TypeLitige).Select(x => x.CustomerId).FirstOrDefaultAsync(cancellationToken: cancellationToken);
            if (claimCustomerId == null)
            {
                await quickAccessService.UpdateOrderStateAsync(customerId, command.OrderNumber, "80", cancellationToken);

                CreateOrderEventCommand createOrderEvent = new CreateOrderEventCommand
                {
                    OrderNumber = command.OrderNumber,
                    EventCode = "20",
                    Comment = command.Comment,
                    OrderState = "80",
                    LockCode = "0"
                };
                await quickAccessService.CreateOrderEventAsync(createOrderEvent, true, cancellationToken);
            }

            if (command.ClaimRetailResult != null)
            {
                foreach (ClaimRetailResult claimRetail in command.ClaimRetailResult)
                {
                    int? packId;
                    if (!string.IsNullOrEmpty(claimRetail.PackNumber))
                    {
                        packId = await packService.GetPackIdByNumberAsync(claimRetail.PackNumber, customerId, cancellationToken);
                    }
                    else
                    {
                        packId = await packService.GetPackIdByTrackingNumberAsync(claimRetail.TrackingNumber, customerId, cancellationToken);
                    }
                    if (packId == null || packId == 0)
                    {
                        if (!string.IsNullOrEmpty(claimRetail.PackNumber))
                        {
                            packId = await packService.GetReturnPackIdByNumberAsync(claimRetail.PackNumber, customerId, cancellationToken);
                        }
                        else
                        {
                            packId = await packService.GetReturnPackIdByTrackingNumberAsync(claimRetail.TrackingNumber, customerId, cancellationToken);
                        }
                    }
                    if (packId == null || packId == 0)
                    {
                        return Result.Failure(await messageService.GetErrorMessage(ClientErrors.TrackingNotFound, cancellationToken));
                    }
                    await AddClaimRetailAsync(litigeNumber, packId.Value, claimRetail.DeclaredAmount, cancellationToken);
                }
                if (claimCustomerId != null)
                {
                    Order? order = await repository.GetQuery<Order>()
                    .FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == command.OrderNumber, cancellationToken: cancellationToken);

                    if (order != null && order.Language == null)
                    {
                        order.Language = string.Empty;
                    }

                    await SendClaimPersonalizedMailAsync(new SendClaimMailRequest { MessageType = 0, TypeLitige = command.TypeLitige, AuthorLogin = userName, AuthorEmail = userEmail, Comment = command.Comment, LitigeNumber = litigeNumber, ExternalReference = command.ExternalReference, Order = order!, LitigeState = "", DestinationEmail = email, CustomerCode = customerCode, CustomerId = customerId }, cancellationToken);
                }
            }
            return Result.Success();
        }
        #endregion

        #region ExistClaimOpenedAsync
        public async Task<bool> ExistClaimOpenedAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string language = userContext.Language;
            string sql = string.Format(null, CompositeFormat.Parse(OrderQueries.SQL_CLAIMOPENED_GET), language);

            int claimId = await repository.GetSqlQuery<int>(sql,
                new MySqlParameter("CustomerId", customerId),
                new MySqlParameter("OrderNumber", orderNumber)).FirstOrDefaultAsync(cancellationToken);

            if (claimId != 0)
                return true;

            return false;
        }
        #endregion

        #region AddLitigeAsync
        public async Task<int> AddLitigeAsync(int customerId, string orderNumber, string typeLitige, string comment, string login, int claimRecipientId, string externalReference)
        {
            Claim claim = new Claim
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                NatureCode = typeLitige,
                StateCode = 0,
                Comment = comment,
                Login = login,
                ClaimRecipientId = claimRecipientId,
                ExternalReference = externalReference
            };

            await repository.AddAsync(claim);

            return claim.ClaimId;
        }
        #endregion

        #region CreateLitigeEventAsync
        public async Task CreateLitigeEventAsync(int customerId, int claimId, string litigeState, string login, string comment, string orderState, string destinationEmail, CancellationToken cancellationToken)
        {
            ClaimEvent claimEvent = new ClaimEvent
            {
                CustomerId = customerId,
                ClaimId = claimId,
                StateCode = Convert.ToInt32(litigeState, CultureInfo.InvariantCulture),
                Login = login,
                Comment = comment,
                EventDate = DateTime.Now,
                OriginOrderStateCode = orderState,
                EmailSender = destinationEmail
            };

            await repository.AddAsync(claimEvent, cancellationToken: cancellationToken);
        }
        #endregion

        #endregion

        #region AddClaimRetailAsync
        public async Task AddClaimRetailAsync(int claimId, int packId, decimal declaredValue, CancellationToken cancellationToken = default)
        {
            ClaimRetail claimRetail = new ClaimRetail
            {
                ClaimId = claimId,
                PackId = packId,
                DeclaredAmount = declaredValue
            };

            await repository.AddAsync(claimRetail, cancellationToken: cancellationToken);
        }
        #endregion

        #region SendClaimPersonalizedMailAsync
        public async Task SendClaimPersonalizedMailAsync(SendClaimMailRequest request, CancellationToken cancellationToken = default)
        {
            string userName = userContext.UserName;
            int[] smcpCustomerIds = { 709, 710, 711, 690, 1111 };

            List<ClaimRecipient> claimRecipients = await repository
                .GetQuery<ClaimRecipient>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            string sender, subject, body, recipient, cc = string.Empty;

            if (smcpCustomerIds.Contains(request.CustomerId))
            {
                (sender, subject, body, recipient, cc) = await BuildSmcpMailAsync(request, userName, claimRecipients, cancellationToken);
            }
            else
            {
                (sender, subject, body, recipient) = OrderHelper.BuildClaimPersonalizedDefaultMail(request, userName, claimRecipients);
            }

            var mailRequest = new MailRequest
            {
                SenderEmail = sender,
                ToEmails = new List<string> { recipient },
                Subject = subject,
                Body = body,
                CCEmails = string.IsNullOrEmpty(cc) ? new List<string>() : new List<string> { cc }
            };

            await mailService.SendEmailAsync(mailRequest);
        }
        #endregion

        #region GetProductsByLabelAsync
        public async Task<List<OrderLineResult>> GetProductsByLabelAsync(GetProductsByLabelQuery query, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            List<OrderLineResult> lineResult = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId &&
                            p.ProductLifeCycleCode != "2" &&
                            p.ProductName!.Contains(query.SearchString))
                .Select(p => new OrderLineResult
                {
                    Code = p.ProductCode!,
                    Label = p.ProductName!,
                    CodeTVA = p.TvaCode,
                    Price = p.UnitPriceIncludingTva ?? 0
                })
                .ToListAsync(cancellationToken: ctx);

            return lineResult;
        }
        #endregion

        #region Order Serial methods

        #region GetSerialsAsync
        public async Task<List<OrderSerialNumber>> GetSerialsAsync(GetSerialsQuery query, CancellationToken ctx)
          => await repository.GetQuery<OrderSerialNumber>()
                .Where(osn => osn.CustomerId == userContext.CustomerId &&
                              osn.OrderNumber == query.OrderNumber &&
                              osn.ProductCode == query.ProductCode)
                .ToListAsync(cancellationToken: ctx);
        #endregion

        #region DeleteSerialAsync
        public async Task DeleteSerialAsync(DeleteSerialCommand command, CancellationToken ctx)
            => await repository.GetQuery<OrderSerialNumber>()
                .Where(osn => osn.CustomerId == userContext.CustomerId &&
                              osn.OrderNumber == command.OrderNumber &&
                              osn.ProductCode == command.ProductCode &&
                              osn.SerialNumber == command.SerialNumber)
                .ExecuteDeleteAsync(cancellationToken: ctx);
        #endregion

        #region AddSerialAsync
        public async Task<Result> AddSerialAsync(AddSerialCommand command, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            OrderSerialNumber orderSerialNumber = new OrderSerialNumber
            {
                CustomerId = customerId,
                OrderNumber = command.OrderNumber,
                ProductCode = command.ProductCode,
                SerialNumber = command.SerialNumber,
                Picking = 0
            };
            await repository.AddAsync(orderSerialNumber, cancellationToken: ctx);
            return Result.Success();
        }
        #endregion

        #endregion

        #region GetAvailableProductLotsAsync
        public async Task<List<ProductLotResult>> GetAvailableProductLotsAsync(GetAvailableProductLotsQuery query, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            List<ProductLotResult> productLotResult = await GetAvailableProductLotsAsync(query.OrderLineId, query.ProductId, ctx);

            List<OrderLineLot> orderLineLots = await repository.GetQuery<OrderLineLot>().Where(x => x.OrderlineId == query.OrderLineId).ToListAsync(cancellationToken: ctx);
            Dictionary<int, OrderLineLot> orderLineLotRecords = orderLineLots
                .ToDictionary(x => x.ProductLotId, x => x);

            foreach (ProductLotResult productLot in productLotResult)
            {
                int reservedQuantity = await GetReservedProductLotQuantityAsync(customerId, query.ProductId, ctx);
                productLot.AvailableLotQuantity -= reservedQuantity;

                if (orderLineLotRecords.TryGetValue(productLot.ProductLotId, out OrderLineLot? matchedLot))
                {
                    productLot.RequestedLotQuantity = matchedLot.Quantity;
                }
            }

            return productLotResult;
        }
        #endregion

        #region ValidateProductLotsAsync
        public async Task<bool> ValidateProductLotsAsync(ValidateProductLotsCommand command, CancellationToken ctx)
        {
            int totalQuantity = 0;

            foreach (ProductLotResult productLot in command.ProductLotList)
            {
                if (productLot.RequestedLotQuantity > productLot.AvailableLotQuantity)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[lotCode]", productLot.ProductLotCode }
                    };

                    throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.RequestedLotQuantityExceedsAvailable,
                    errorParams,
                    ctx
                    );
                }
                totalQuantity += productLot.RequestedLotQuantity;
            }

            if (totalQuantity > command.Quantity)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TotalQuantityMismatch, ctx);
            }

            await RecordAvailableLotsAsync(command.OrderLineId, command.ProductLotList, ctx);
            return true;
        }
        #endregion

        #region PrintSingleDocumentAsync
        public async Task<Result> PrintSingleDocumentAsync(PrintSingleDocumentCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, ctx);
            string userName = credentials?.Username ?? string.Empty;
            string password = credentials?.Password ?? string.Empty;

            string printerParcelUrl = (await printerService.GetPrinterByNameAsync(command.PrinterParcelName, ctx))!.Url;
            string baseUrl = printerParcelUrl + "/CrossDocument.asmx";

            Guid documentId = new Guid(command.DocumentGuid);
            Result result;
            switch (command.CurrentDocumentType)
            {
                case "GIFT_CARD":
                    result = await CallPrintDocumentByIdAsync(baseUrl, command.PrinterDocumentSpeciauxName, 1, documentId, 1, userName, password);
                    break;
                case "CARRIER LABEL":
                case "RETURN_PARCEL":
                    result = await CallPrintDocumentByIdAsync(baseUrl, command.PrinterParcelName, 1, documentId, 1, userName, password);
                    break;
                case "TRUCK_DOC":
                    result = await CallPrintDocumentByIdAsync(baseUrl, command.PrinterParcelName, 1, documentId, 1, userName, password);
                    break;
                default:
                    result = await CallPrintDocumentByIdAsync(baseUrl, command.PrinterDocumentName, 2, documentId, 1, userName, password);
                    break;
            }

            return result;
        }
        #endregion

        #region CallPrintDocumentByIdAsync
        public async Task<Result> CallPrintDocumentByIdAsync(string baseUrl, string printerName, int tray, Guid documentId, int copies, string username, string password)
        {
            string? printerUrl = configuration["SoapBaseUrls:WsPrinter"];
            string bodyXml = $@"<PrintDocumentById xmlns=""{printerUrl}"">
                            <printerName>{printerName}</printerName>
                            <tray>{tray}</tray>
                            <documentId>{documentId}</documentId>
                            <copies>{copies}</copies>
                           </PrintDocumentById>";

            Result result = await soapRequestService.SendAsync(
               baseUrl: baseUrl,
               serviceName: "CrossDocument",
               actionName: "PrintDocumentById",
               bodyXml: bodyXml,
               username: username,
               password: password,
               soapNamespace: printerUrl
           );
            return result;
        }
        #endregion

        #region GetOrderDocumentPdfAsync
        public async Task<Result> GetOrderDocumentPdfAsync(GetOrderDocumentPdfQuery query, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            var shipmentCredentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, ctx);
            try
            {
                List<string[]> documentsId = await GetOrderDocumentsIdAsync(customerId, query.OrderNumber);

                foreach (string[] documentId in documentsId)
                {
                    bool match = string.IsNullOrEmpty(query.DocId)
                        ? documentId[1].Equals(query.DocType, StringComparison.OrdinalIgnoreCase)
                        : documentId[0].Equals(query.DocId, StringComparison.OrdinalIgnoreCase);

                    if (match)
                    {
                        string baseUrl = configuration["SoapBaseUrls:WsDocument"]!;
                        string bodyXml = $@"<GetById xmlns=""{baseUrl}"">
                                          <documentId>{documentId[0]}</documentId>
                                        </GetById>";

                        Result responseXml = await soapRequestService.SendAsync(
                            baseUrl: baseUrl,
                            serviceName: "Document",
                            actionName: "GetById",
                            bodyXml: bodyXml,
                            username: shipmentCredentials.Username,
                            password: shipmentCredentials.Password
                        );

                        XDocument xmlDoc = XDocument.Parse(responseXml.Data!.ToString()!);
                        XNamespace ns = baseUrl;

                        XElement? result = xmlDoc.Descendants(ns + "GetByIdResult").FirstOrDefault();
                        if (result != null)
                        {
                            string? contentBase64 = result.Element(ns + "Content")?.Value;
                            byte[] contentBytes = Convert.FromBase64String(contentBase64!);
                            return Result.Success(contentBytes);
                        }
                    }
                }

                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.SomethingWentWrong, ctx));
            }
            catch (Exception ex)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.InternalServerError(ex.Message), ctx));
            }
        }
        #endregion

        #region RePrintAsync
        public async Task<Result> RePrintAsync(RePrintCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ShipmentResult credentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, ctx);
            string userName = credentials.Username!;
            string password = credentials.Password!;
            string printerParcelUrl = (await printerService.GetPrinterByNameAsync(command.PrinterParcelName, ctx))!.Url;
            string baseUrl = printerParcelUrl + "/CrossDocument.asmx";
            string parcelId = "";
            if (!command.PackNumber.StartsWith("RET", StringComparison.Ordinal))
            {
                parcelId = await packService.GetParcelReprintIdByPackNumberAsync(customerId, command.PackNumber, ctx);
            }
            else
            {
                parcelId = await packService.GetReturnParcelReprintIdByPackNumberAsync(customerId, command.PackNumber, ctx);
            }

            if (string.IsNullOrEmpty(parcelId))
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.PackNumberUnknown, ctx));
            }
            RePrintResult reprintResult = new RePrintResult();

            if (command.PrinterParcelFormat == "PDF")
            {
                reprintResult.PrinterA4Documents.Add(parcelId + "=1;");
            }
            else
            {
                reprintResult.PrinterParcelDocuments.Add(parcelId + "=1;");
            }

            if (!string.IsNullOrEmpty(printerParcelUrl))
            {
                Result result = await CallPrintDocumentByIdAsync(baseUrl, command.PrinterParcelName, 1, new Guid(parcelId), 1, userName!, password!);
                if (!result.IsSuccess)
                    return result;
            }
            return Result.Success(reprintResult);
        }
        #endregion

        #region GetDocumentByIdAsync
        public async Task<Result> GetDocumentByIdAsync(GetDocumentByIdQuery query, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, ctx);
            string userName = credentials?.Username ?? string.Empty;
            string password = credentials?.Password ?? string.Empty;
            string baseUrl = configuration["SoapBaseUrls:WsDocument"]!;

            string bodyXml = $@"<GetById xmlns=""{baseUrl}"">
                                          <documentId>{query.DocumentId}</documentId>
                                        </GetById>";

            Result responseXml = await soapRequestService.SendAsync(
                baseUrl: baseUrl,
                serviceName: "Document",
                actionName: "GetById",
                bodyXml: bodyXml,
                username: userName,
                password: password
            );

            XDocument xmlDoc = XDocument.Parse(responseXml.Data!.ToString()!);
            XNamespace ns = baseUrl;

            XElement? result = xmlDoc.Descendants(ns + "GetByIdResult").FirstOrDefault();
            if (result != null)
            {
                string? contentBase64 = result.Element(ns + "Content")?.Value;
                byte[] contentBytes = Convert.FromBase64String(contentBase64);
                return Result.Success(contentBytes);
            }
            return Result.Failure(await messageService.GetErrorMessage(ClientErrors.SomethingWentWrong, ctx));
        }
        #endregion

        #region CancelPackAsync
        public async Task<Result> CancelPackAsync(CancelPackCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            string orderNumber = command.OrderNumber;
            string commandPackNumber = command.PackNumber?.Trim()!;

            return await repository.ExecuteInTransactionAsync(async () =>
            {
                List<Pack> allPacks = await repository
                    .GetQuery<Pack>()
                    .Where(p => p.CustomerId == customerId && p.OrderNumber == orderNumber)
                    .ToListAsync(ctx);

                List<Pack> remainingPacks = allPacks
                    .Where(p => !string.Equals(p.PackNumber?.Trim(), commandPackNumber, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                List<XLFlowPackResult> xlFlowPackResults = new List<XLFlowPackResult>();

                List<PackRetail> packRetails = await repository
                        .GetQuery<PackRetail>()
                        .Where(r => r.CustomerId == customerId && remainingPacks.Select(rp => rp.PackNumber).Contains(r.PackNumber))
                        .ToListAsync(ctx);

                foreach (Pack pack in remainingPacks)
                {
                    List<XLFlowPackResult.PackRetailResult> retailResult = packRetails
                        .Where(x => x.PackNumber == pack.PackNumber)
                        .Select(r => new XLFlowPackResult.PackRetailResult
                        {
                            ProductCode = r.ProductCode,
                            ProductQuantity = r.Quantity
                        })
                        .ToList();

                    xlFlowPackResults.Add(new XLFlowPackResult
                    {
                        Retails = retailResult
                    });
                }

                await CheckUserAndDeletePacksAsync(customerId, orderNumber, ctx);

                await quickAccessService.WsShipmentCancelOrderAsync(orderNumber, customerId, ctx);
                return await packService.CreatePacksAsync(orderNumber, command.PrinterParcelFormat, xlFlowPackResults, ctx);

            }, ctx);
        }
        #endregion

        #region GetOrderNumberAsync
        public async Task<int> GetOrderNumberAsync(GetOrderNumberQuery query, CancellationToken ctx = default)
          => await repository.GetQuery<Order>()
                .Where(x => x.CustomerId == userContext.CustomerId && x.OrderNumberMother == query.OrderNumberMother)
                .CountAsync(ctx);
        #endregion

        #region CancelPacksAsync
        public async Task<bool> CancelPacksAsync(CancelPacksCommand command, CancellationToken ctx = default)
        {
            int customerId = userContext.CustomerId;
            string orderNumber = command.OrderNumber;

            Result result = await quickAccessService.WsShipmentCancelOrderAsync(orderNumber,
                customerId,
                ctx);

            if (result.IsFailure)
            {
                throw CustomExceptionHelper.ThrowCustomException(result.Error);
            }
            return await CheckUserAndDeletePacksAsync(customerId, orderNumber, ctx);
        }
        #endregion

        #region GetProductLotsInPacksByOrderAsync
        private async Task<List<ProductLot>> GetProductLotsInPacksByOrderAsync(int customerId,
            string orderNumber, CancellationToken ctx)
            => await repository
                .GetSqlQuery<ProductLot>(OrderQueries.SQL_PRODUCT_LOTS_IN_PACKS_OF_AN_ORDER_GET,
                new { CustomerId = customerId, OrderNumber = orderNumber }).ToListAsync(ctx);
        #endregion

        #region ResetExpediedQuantityAsync
        private async Task ResetExpediedQuantityAsync(int customerId, string orderNumber, CancellationToken ctx = default)
            => await repository
                .GetQuery<OrderLine>()
                .Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(ol => ol.SentQuantity, 0), ctx);
        #endregion

        #region TryToUpdateBurstGlobalStateIfMonoAsync
        private async Task<bool> TryToUpdateBurstGlobalStateIfMonoAsync(int customerId, string orderNumber, List<ProductLot> packProductLots, Action<string> setComment, CancellationToken ctx = default)
        {
            BurstGlobal? burstglobal = await GetBurstGlobalByOrderNumberAsync(customerId, orderNumber, ctx);
            if (burstglobal?.State == 2)
            {
                await UpdateBurstGlobalStateAsync(orderNumber, customerId, 1, ctx);
                if (await globalCustomerService.GetParameterValueAsync(customerId, "RAMASSE_MONO", ctx) == "1")
                {
                    List<StockSupport> stockSupports = new List<StockSupport> { new StockSupport { StockSupportTypeId = (int)Domain.Shared.StockSupportType.RamasseMono } };
                    List<StockSupport> stockSupportList = await stockSupportService.CreateStockSupportsAsync(stockSupports, null, ctx);
                    StockSupport? stockSupport = stockSupportList.FirstOrDefault();
                    if ((StockSupportState)stockSupport!.StockSupportStateId != StockSupportState.Picking)
                    {
                        stockSupport.StockSupportStateId = (int)StockSupportState.Picking;
                        await stockSupportService.SetStockSupportStateAsync(stockSupport, ctx);
                    }
                    OrderLineResult? product = await productService.GetProductByCodeAsync(burstglobal!.ProductCode!, ctx);
                    StockSupportProduct stockSupportProduct = new StockSupportProduct
                    {
                        StockSupportId = stockSupport.StockSupportId,
                        CustomerId = customerId,
                        Quantity = 1,
                        ProductId = product?.ProductId ?? 0,
                        ProductLotId = packProductLots.FirstOrDefault()?.ProductLotId
                    };
                    await stockSupportService.CreateOrUpdateQuantityStockSupportProductAsync(stockSupportProduct, ctx);
                    Domain.Models.StockSupportType? stockSupportType = await stockSupportService.GetTheTypeOfAStockSupportAsync(stockSupport.StockSupportTypeId);
                    setComment?.Invoke($"Le support ramasse Mono {stockSupportType?.TypePrefixCode + stockSupport.StockSupportId.ToString(CultureInfo.InvariantCulture).PadLeft(7, '0')} est créé, pensez à l'utiliser pour coliser votre commande! ");
                }
                return true;
            }
            return false;
        }
        #endregion

        #region GetBurstGlobalByOrderNumberAsync
        public async Task<BurstGlobal?> GetBurstGlobalByOrderNumberAsync(int customerId, string orderNumber, CancellationToken ctx)
        => await repository
                .GetQuery<BurstGlobal>()
                .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, cancellationToken: ctx);
        #endregion

        #region UpdateBurstGlobalStateAsync
        private async Task UpdateBurstGlobalStateAsync(string orderNumber, int customerId, int state, CancellationToken ctx)
              => await repository
                .GetQuery<BurstGlobal>()
                .Where(x => x.OrderNumber == orderNumber && x.CustomerId == customerId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(bg => bg.State, state), ctx);
        #endregion

        #region DeleteOrderDocumentsAsync
        private async Task DeleteOrderDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            int customerType = (await globalCustomerService
                                .GetCustomerByIdAsync(userContext.CustomerId, cancellationToken))?.CustomerType ?? 0;

            var query = repository
                .GetQuery<OrderDocument>()
                .Where(od => od.CustomerId == customerId && od.OrderNumber == orderNumber);

            if (customerType == 0)
                query = query.Where(od => od.TemporaryPackId != null);

            await query.ExecuteDeleteAsync(cancellationToken);
        }
        #endregion

        #region GetOrderByNumberAsync
        public async Task<Order?> GetOrderByNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            Order? order = await repository
               .GetQuery<Order>()
               .Where(o => o.CustomerId == customerId && o.OrderNumber == orderNumber)
               .FirstOrDefaultAsync(cancellationToken);

            return order;
        }
        #endregion

        #region CheckUserAndDeletePacksAsync
        private async Task<bool> CheckUserAndDeletePacksAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            string comment = string.Empty;
            Order? order = await GetOrderByNumberAsync(customerId, orderNumber, cancellationToken);
            if (order == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, cancellationToken);
            }

            if (order.StateCode != "102")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CannotCancelPacksDueToOrderState, cancellationToken);
            }
            UserInfoResult? authenticationUser = await globalCustomerService.GetCurrentUserAsync(cancellationToken);
            if (authenticationUser == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AuthenticatedUserNotFound, cancellationToken);
            }
            bool isAuthorized = await brandService.IsBrandAuthorizedAsync(customerId, order!.BrandCode!, authenticationUser.AuthenticationUserId, cancellationToken);
            if (!isAuthorized)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UserNotAuthorizedToCancelPackages, cancellationToken);

            bool isThisBoxUsedForOtherOrders = await orderBoxService.IsThisBoxUsedForOtherOrdersAsync(customerId, orderNumber, cancellationToken);
            string orderBoxNumber = await orderBoxService.GetBoxNumberAsync(customerId, orderNumber, cancellationToken);
            if (userContext.SelectedApplication != AppConsts.SelectedApplication.EasyInject)
            {
                await expeditionService.DeleteTemporaryPackAsync(customerId, orderNumber, cancellationToken);
                if (!isThisBoxUsedForOtherOrders)
                {
                    await orderBoxService.TryUpdateBoxControlStateAsync(orderNumber, customerId, 0, cancellationToken);
                }
            }
            List<string> packNumbers = await packService.GetPackNumbersAsync(customerId, orderNumber, cancellationToken);
            List<ProductLot> packProductLots = await GetProductLotsInPacksByOrderAsync(customerId, orderNumber, cancellationToken);

            await packService.DeletePackRetailByPackNumbersAsync(customerId, packNumbers, cancellationToken);
            await packService.DeletePackByNumberAsync(customerId, packNumbers, cancellationToken);
            await packService.DeletePackReturnsAsync(customerId, orderNumber, cancellationToken);

            order.StateCode = "101";
            order.DocumentPrinted = 0;
            await repository.UpdateAsync(order, true, cancellationToken);
            await ResetExpediedQuantityAsync(customerId, orderNumber, cancellationToken);
            if (!isThisBoxUsedForOtherOrders)
            {
                await orderBoxService.UpdateBoxStateAsync(orderNumber, customerId, 0, cancellationToken);
                await TryToUpdateBurstGlobalStateIfMonoAsync(customerId, orderNumber, packProductLots, msg => comment = msg, cancellationToken);
                if (!string.IsNullOrWhiteSpace(orderBoxNumber))
                {
                    comment += $" Le colisage est annulé. la commande est dans le {orderBoxNumber} ";
                }
            }
            else
            {
                string customerCode = (await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken))!.Code;
                string boxNumber = $"BAC_C_{customerCode}_{orderNumber}";
                await orderBoxService.CreateOrderBoxAsync(customerId, boxNumber, orderNumber, cancellationToken);
                comment += $"Le colisage est annulé. Le BAC original a déjà été réutilisé pour une autre préparation. Un BAC virtuel est créé {boxNumber}";
            }

            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
            {
                OrderNumber = orderNumber,
                EventCode = "20",
                Comment = comment,
                OrderState = "101",
                LockCode = "0"
            }, true, cancellationToken);
            await DeleteOrderDocumentsAsync(customerId, orderNumber, cancellationToken);
            return true;
        }
        #endregion

        #region GenerateReturnLabelAsync
        public async Task<Result> GenerateReturnLabelAsync(GenerateReturnLabelCommand command, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            ShipmentResult shipmentCredentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, cancellationToken);

            Result generateReturnParcelFileResult = await expeditionService.GenerateReturnParcelFileAsync(customerId, command.OrderNumber, shipmentCredentials!.Username!, shipmentCredentials!.Password!, command.CarrierReturn, true, true, cancellationToken);
            if (generateReturnParcelFileResult.IsFailure)
            {
                return generateReturnParcelFileResult;
            }
            GenerateReturnParcelFileResult returnFile = (GenerateReturnParcelFileResult)generateReturnParcelFileResult.Data!;
            if (command.ToSend)
            {
                string customerGuid = userContext.CustomerGuid.ToString();
                await SendReturnParcelAsync(customerGuid,
                    command.OrderNumber,
                    command.Email,
                    command.EmailCc,
                    returnFile.FileName,
                    cancellationToken);
            }
            string fileToDownload = Path.Combine(configuration["TemporaryPath"]!, returnFile.FileName);

            if (!File.Exists(fileToDownload))
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.ReturnLabelFileNotFound, cancellationToken));

            byte[] document = File.ReadAllBytes(fileToDownload);
            GenerateReturnLabelResult generateReturnLabelResult = new GenerateReturnLabelResult()
            {
                Packs = returnFile.Packs,
                Document = document
            };
            return Result.Success(generateReturnLabelResult);
        }
        #endregion

        #region SendReturnParcelAsync
        public async Task<Result> SendReturnParcelAsync(string customerGuid, string orderNumber, string email, string emailcc, string fileName, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string customerName = await quickAccessService.GetCustomerNameAsync(customerId, cancellationToken);

            string subject = $"Etiquette retour {customerName} - Commande {orderNumber}";
            string message = $"""
                         Bonjour,

                         Veuillez trouver en pièce jointe l'étiquette à imprimer et à utiliser pour nous retourner le ou les articles de votre commande n°{orderNumber}.
                         Les instructions sont spécifiées sur la partie droite du document.

                         Bien cordialement,
                         """;
            int CustomerId = userContext.CustomerId;

            Order? order = await repository.GetQuery<Order>()
                .FirstOrDefaultAsync(o => o.CustomerId == CustomerId && o.OrderNumber == orderNumber, cancellationToken);

            if (order != null)
            {
                Brand? brand = await brandService.GetBrandByCodeAsync(CustomerId, order.BrandCode!, cancellationToken);

                if (brand != null)
                {
                    if (!string.IsNullOrWhiteSpace(brand.ReturnMailSignature))
                    {
                        message += brand.ReturnMailSignature;
                    }
                    else
                    {
                        message += $"Votre service client {customerName}.";
                    }

                    if (!string.IsNullOrWhiteSpace(brand.ReturnMailSubjet))
                    {
                        subject = brand.ReturnMailSubjet;
                    }
                }
                else
                {
                    message += $"Votre service client {customerName}.";
                }
            }
            else
            {
                message += $"Votre service client {customerName}.";
            }

            StandardListResult? sender = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.Customer>()
            .Where(x => x.CustomerId.ToString() == customerGuid)
            .Select(x => new StandardListResult
            {
                Id = x.RelationshipMailSenderName,
                Information = x.RelationshipMailReply,
                Label = x.RelationshipMailCopy
            })
            .FirstOrDefaultAsync(cancellationToken);


            string senderEmail = sender != null && !string.IsNullOrEmpty(sender.Id)
                ? $"{sender.Id}@crosslog.com"
                : "noreply@crosslog.com";

            //Prepare MailRequest
            MailRequest mailRequest = new MailRequest
            {
                FromEmail = senderEmail,
                ToEmails = new List<string> { email },
                Subject = subject,
                Body = message.Replace("\r\n", "<br/>", StringComparison.Ordinal),
                Attachments = new List<IFormFile>()
            };

            if (!string.IsNullOrWhiteSpace(emailcc))
            {
                mailRequest.ToEmails.Add(emailcc);
            }

            string filePath = Path.Combine(ToolsHelper.GetTemporaryPath(configuration), fileName);

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                FormFile formFile = new FormFile(stream, 0, stream.Length, null!, fileName)
                {
                    Headers = new HeaderDictionary(),
                    ContentType = "application/pdf"
                };

                mailRequest.Attachments.Add(formFile);
            }

            var result = await mailService.SendEmailAsync(mailRequest);
            if (result.IsFailure)
            {
                throw CustomExceptionHelper.ThrowCustomException(result.Error);
            }

            return result;
        }
        #endregion

        #region ResendAsync
        public async Task<Result> ResendAsync(ResendCommand command, CancellationToken cancellationToken = default)
        {
            List<ResendPackCommand> hasPacks = command.Packs.Where(p => p.ParcelId.HasValue).ToList();
            if (hasPacks?.Count > 0)
            {
                int customerId = userContext.CustomerId;
                string customerName = await quickAccessService.GetCustomerNameAsync(customerId, cancellationToken);
                string subject = $"Etiquette retour {customerName} - Commande {command.OrderNumber}";

                string message = $"""
                 Bonjour,

                 Veuillez trouver en pièce jointe l'étiquette à imprimer et à utiliser pour nous retourner le ou les articles de votre commande n°{command.OrderNumber}.
                 Les instructions sont spécifiées sur la partie droite du document.

                 Bien cordialement,
                 Votre service client {customerName}.
                 """;
                MailRequest mailRequest = new MailRequest
                {
                    ToEmails = new List<string> { command.EmailTo },
                    Subject = subject,
                    Body = message.Replace("\r\n", "<br/>", StringComparison.Ordinal),
                    Attachments = new List<IFormFile>()
                };

                if (!string.IsNullOrWhiteSpace(command.EmailCc))
                {
                    mailRequest.ToEmails.Add(command.EmailCc);
                }

                foreach (ResendPackCommand? pack in command.Packs.Where(p => p.ParcelId.HasValue))
                {
                    Result result = await GetDocumentByIdAsync(new GetDocumentByIdQuery
                    {
                        DocumentId = pack.ParcelId!.Value.ToString()
                    }, cancellationToken);

                    if (!result.IsSuccess)
                    {
                        return Result.Failure(await messageService.GetErrorMessage(ClientErrors.SomethingWentWrong, cancellationToken));
                    }

                    byte[] documentBytes = (byte[])result.Data!;

                    MemoryStream stream = new MemoryStream(documentBytes);
                    FormFile formFile = new FormFile(stream, 0, documentBytes.Length, null!, $"{pack.PackNumber}.pdf")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = "application/pdf"
                    };

                    mailRequest.Attachments.Add(formFile);
                }

                return await mailService.SendEmailAsync(mailRequest);
            }
            else
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NoPacksParcelId, cancellationToken));
            }

        }
        #endregion

        #region IsPartialExpeditionAuthorizedAsync
        private async Task<bool> IsPartialExpeditionAuthorizedAsync(int customerId, CancellationToken cancellationToken)
             => await globalCustomerService.GetParameterValueAsync(
                customerId,
                AppConsts.OrderConsts.AUTORIZE_PARTIAL_EXPEDITION,
                cancellationToken) == "1";
        #endregion

        #region BuildSmcpMailAsync
        private async Task<(string sender, string subject, string body, string recipient, string cc)> BuildSmcpMailAsync(
            SendClaimMailRequest request,
            string userName,
            List<ClaimRecipient> claimRecipients,
            CancellationToken cancellationToken)
        {
            string sender = "LitigeSMCP@crosslog.fr";
            string cc = "test.smcp@gmail.com";
            string brand = OrderHelper.GetBrand(request.CustomerCode);
            string destinationCode = await GetDestinationCodeAsync(request.Order, cancellationToken);
            string subject = $"{brand} {destinationCode} / {request.Order.OrderNumber} - {request.ClaimNature.Label}";
            string link = $"https://crossdesk360.com/crossdesk/easy-colis/DetailLitige.aspx?LitigeNumber={request.LitigeNumber}";

            string recipient = request.DestinationEmail;
            string body;

            switch (request.MessageType)
            {
                case 0:
                    body = OrderHelper.BuildClaimPersonalizedSmcpBody("Un nouveau litige vient d'être créé", request, userName, link);
                    break;

                case 8:
                    body = OrderHelper.BuildClaimPersonalizedSmcpBody("Un litige vient de vous être réattribué", request, userName, link);
                    break;

                case 9:
                    body = OrderHelper.BuildClaimPersonalizedSmcpBody("Un litige vient de vous être affecté", request, userName, link);
                    break;

                default:
                    recipient = await ResolveSmcpRecipientAsync(request, userName, claimRecipients, cancellationToken);
                    body = OrderHelper.BuildClaimPersonalizedSmcpResponseBody(request, userName, link);
                    break;
            }

            return (sender, subject, body, recipient, cc);
        }
        #endregion

        #region ResolveSmcpRecipientAsync
        private async Task<string> ResolveSmcpRecipientAsync(
            SendClaimMailRequest request,
            string userName,
            List<ClaimRecipient> claimRecipients,
            CancellationToken cancellationToken)
        {
            if (!request.AuthorLogin.Equals(userName, StringComparison.OrdinalIgnoreCase))
                return request.AuthorEmail;

            try
            {
                var claimEvents = await repository
                    .GetQuery<ClaimEvent>()
                    .Where(x => x.ClaimId == request.LitigeNumber)
                    .AsNoTracking()
                    .OrderBy(x => x.EventDate)
                    .ToListAsync(cancellationToken);

                return claimEvents.FirstOrDefault()?.EmailSender ??
                       claimRecipients.First(x => x.ClaimRecipientId == request.ClaimNature.ClaimRecipientId!.Value).Email;
            }
            catch
            {
                return claimRecipients.First(x => x.ClaimRecipientId == request.ClaimNature.ClaimRecipientId!.Value).Email;
            }
        }
        #endregion

        #region ResetOrderLineReservedQuantityAsync
        private async Task<string> GetDestinationCodeAsync(Order order, CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrEmpty(order.ServiceCode) && order.ServiceCode.Length == 10)
            {
                string[] parts = order.ServiceCode.Split('_');
                return parts.Length > 1 ? parts[1] : "--";
            }

            return await repository
                .GetQuery<DeliveryAddress>()
                .Where(a =>
                    a.CustomerId == order.CustomerId &&
                    a.OrderNumber == order.OrderNumber)
                .Select(x => x.Country)
                .FirstOrDefaultAsync(cancellationToken) ?? "--";
        }
        #endregion

        #region ResetOrderLineReservedQuantityAsync
        public async Task ResetOrderLineReservedQuantityAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken = default)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>().Where(ol => ol.CustomerId == customerId && ol.OrderNumber == orderNumber).FirstOrDefaultAsync(cancellationToken);
            if (orderLine != null)
            {
                orderLine.CurrentQuantity = 0;
                await repository.UpdateAsync<OrderLine>(orderLine, saveChanges, cancellationToken);
            }
        }
        #endregion

        #region CreateStockMovementAsync
        private async Task CreateStockMovementAsync(int customerId, string productCode, CancellationToken cancellationToken)
           => await repository.AddAsync(new StockMovement
           {
               CustomerId = customerId,
               Code = productCode,
               Date = DateTime.Now,
               Type = 0
           }, true, cancellationToken);
        #endregion

        #region GetLanguageIdAsync
        private async Task<int> GetLanguageIdAsync(string languageCode, CancellationToken cancellationToken = default)
        => await repository.GetQuery<Language>()
                .Where(l => l.Code == languageCode)
                .Select(l => l.LanguageId)
                .FirstOrDefaultAsync(cancellationToken);
        #endregion

        #region RecordAvailableLotsAsync
        private async Task RecordAvailableLotsAsync(int orderLineId, List<ProductLotResult> productLotList, CancellationToken cancellationToken)
        {
            await repository.GetQuery<OrderLineLot>()
            .Where(x => x.OrderlineId == orderLineId)
            .ExecuteDeleteAsync(cancellationToken);

            List<OrderLineLot> productLot = productLotList
                .Where(x => x.RequestedLotQuantity > 0)
                .Select(x => new OrderLineLot
                {
                    OrderlineId = orderLineId,
                    ProductLotId = x.ProductLotId,
                    Quantity = x.RequestedLotQuantity
                }).ToList();

            await repository.AddRangeAsync(productLot, cancellationToken: cancellationToken);
        }
        #endregion

        #region GetOrderDocumentsIdAsync
        private async Task<List<string[]>> GetOrderDocumentsIdAsync(int customerId, string orderNumber)
        {
            List<string[]> result = await repository.GetQuery<OrderDocument>()
                .Where(od => od.CustomerId == customerId &&
                             od.OrderNumber == orderNumber &&
                             od.DocumentType != "CARRIER LABEL")
                .Select(od => new string[]
                {
                    od.DocumentId,
                    od.DocumentType,
                    od.Copies.ToString(CultureInfo.InvariantCulture),
                    od.TemporaryPackId.HasValue ? od.TemporaryPackId.Value.ToString(CultureInfo.InvariantCulture) : "0"
                })
                .ToListAsync();

            return result;
        }
        #endregion
    }
}
