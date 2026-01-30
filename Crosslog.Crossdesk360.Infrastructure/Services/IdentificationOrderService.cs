using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseIdentificationOrder;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetSupplierOrderRetail;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.OrderReturnResult;
using static Crosslog.Crossdesk360.Domain.RequestModels.SupplierOrderRequests;
using ProductEntity = Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.ProductEntity;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class IdentificationOrderService(
            IGlobalCustomerRepository repository,
            IGlobalCustomerService globalService,
            IUserContext userContext,
            IReturnService returnService,
            IQuickAccessService quickAccessService,
            IMailService mailService,
            IOrderService orderService,
            IToolsService toolService,
            ISupplierOrderService supplierOrderService,
            ICustomExceptionService customExceptionService
            ) : IIdentificationOrderService
    {
        public async Task<IdentificationOrderListResult> GetSupplierOrdersListAsync(IdentificationOrderQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            query.ProductsCodes = await GetProductCodesAsync(customerId, query.ProductsCodes, token);
            var supplierOrders = await GetSupplierOrdersListAsync(query, customerId, token);
            SupplierOrderRetailResult lineResults = new SupplierOrderRetailResult();

            if (supplierOrders.Count != 1)
            {
                return new IdentificationOrderListResult
                {
                    IdentificationOrderResult = supplierOrders
                };
            }
            if (query.ArrivalId is null or <= 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ArrivalIdIsMandatory, token);
            }

            bool RedirectToReceptionProduit = false;
            bool RedirectToIdentificationProduit = false;
            var order = supplierOrders[0];
            if (order.State == "30" && query.ProductsCodes.Count == 1)
            {
                GetSupplierOrderRetailQuery orderRetailQuery = new()
                {
                    OrderNumber = order.OrderNumber,
                    ProductCode = query.ProductsCodes[0]
                };
                lineResults = await GetSupplierOrdersRetailsAsync(orderRetailQuery, token);
                if(lineResults.Lines.Count > 0)
                {
                    RedirectToReceptionProduit = true;
                }
            }
            else
            {
                RedirectToIdentificationProduit = true;
            }

            return new IdentificationOrderListResult
            {
                IdentificationOrderResult = supplierOrders,
                LineResult = lineResults.Lines,
                RedirectToIdentificationProduit = RedirectToIdentificationProduit,
                RedirectToReceptionProduit = RedirectToReceptionProduit
            };
        }
        public async Task CloseArrivalOrderAsync(int arrivalRetailId, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            SqlBuilder customerIdBuilder = IdentificationOrderQueries.SQL_GET_SUPPLIER_ARRIVAL_CUSTOMERID(arrivalRetailId);
            string customerIdSql = customerIdBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            IdentificationOrderCustomerIdEFQueryResult? customerIdResult = await repository.GetSqlQuery<IdentificationOrderCustomerIdEFQueryResult>
                                                                            (customerIdSql, customerIdBuilder.GetMySqlParams()).FirstOrDefaultAsync(token);

            SqlBuilder arrivalStateBuilder = IdentificationOrderQueries.SQL_GET_SUPPLIER_ARRIVAL_STATUS(customerId, arrivalRetailId);
            string arrivalStateSql = arrivalStateBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            IdentificationOrderStateEFQueryResult? arrivalStateResult = await repository.GetSqlQuery<IdentificationOrderStateEFQueryResult>
                                                                            (arrivalStateSql, arrivalStateBuilder.GetMySqlParams()).FirstOrDefaultAsync(token);

            int state = (customerIdResult?.CustomerId != 0 ? arrivalStateResult?.State : 5) ?? 5;

            if (state == 0 || state == 2)
            {
                await UpdateArrivalRetailStatusAsync(arrivalRetailId, 3, token);
            }
            else
            {
                switch (state)
                {
                    case 1:
                        await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PendingProblemResolution, token);
                        break;
                    case 3:
                        await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ArrivalNumberAlreadyProcessed, token);
                        break;
                    case 5:
                        await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ArrivalNumberUnknown, token);
                        break;
                }
            }
        }
        private async Task<List<IdentificationOrderResult>> GetSupplierOrdersListAsync(IdentificationOrderQuery query, int customerId, CancellationToken token)
        {
            string blockDynamicCommandeFournisseur = await globalService.GetParameterValueAsync(customerId, "block_dynamic_cf", token);

            string sqlQuery = IdentificationOrderQueries.BuildIdentificationOrderQuery(query, customerId);
            var sqlResult = await repository.GetSqlQuery<IdentificationOrderEFQueryResult>(sqlQuery).ToListAsync(token);
            var result = sqlResult.Adapt<List<IdentificationOrderResult>>() ?? new List<IdentificationOrderResult>();

            if (blockDynamicCommandeFournisseur == "0" && result.Count == 0
                    && query.ProductsCodes.Count == 1 && string.IsNullOrEmpty(query.OrderNumber)
                    && string.IsNullOrEmpty(query.ProductLabel) && string.IsNullOrEmpty(query.SupplierName))
            {
                result = await GetSupplierOrdersAsync(query, customerId, token);
            }
            return result;
        }
        public async Task<SupplierOrderRetailResult> GetSupplierOrdersRetailsAsync(GetSupplierOrderRetailQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string productCodeInternal = string.Empty;
            if (!string.IsNullOrEmpty(query.ProductCode))
            {
                productCodeInternal = await toolService.GetProductCodeAsync(customerId, query.ProductCode, token);
            }
            SqlBuilder sqlBuilder = IdentificationOrderQueries.SQL_COMMANDE_FOURNISSEUR_PRODUIT_SEARCH(customerId, query.OrderNumber, productCodeInternal, query.ProductLabel);
            string sql = sqlBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            List<SupplierOrderProductEFQueryResult>? supplierOrderProducts = await repository.GetSqlQuery<SupplierOrderProductEFQueryResult>(sql, sqlBuilder.GetMySqlParams()).ToListAsync(token);

            if (supplierOrderProducts == null || supplierOrderProducts.Count == 0) return new SupplierOrderRetailResult { };

            string? supplierOrderComment = supplierOrderProducts
                .Select(p => p.Comment)
                .FirstOrDefault(c => !string.IsNullOrEmpty(c));
            
            var dict = new Dictionary<string, SupplierOrderLineResult>();
            foreach (var a in supplierOrderProducts)
            {
                string productLotCode = a.ProductLotCode ?? string.Empty;
                string dictKey = $"{a.ProductCode}_{productLotCode}";

                if (!dict.TryGetValue(dictKey, out var line))
                {
                    line = new SupplierOrderLineResult
                    {
                        CurrentQuantity = a.CurrentQuantity ?? 0,
                        SupplierOrderRetailId = a.SupplierOrderRetailId,
                        Number = a.OrderNumber,
                        ProductCode = a.ProductCode ?? string.Empty,
                        ProductCodeInfo = a.ProductCodeInformation,
                        Quantity = a.InitialQuantity ?? 0,
                        CrossdockingQuantity = a.DockingQuantity ?? 0,
                        PickingQuantity = a.PickingQuantity ?? 0,
                        ResupplyThreshold = a.ResupplyThreshold ?? 0,
                        ProductLabel = a.ProductName ?? string.Empty,
                        Description = a.Description,
                        ProductLotCode = productLotCode,
                        ExpiredDate = a.ExpiredDate,
                        ProductLocationType = a.DefaultLocationType,
                        ProductUrl = a.PictureUrl,
                        ProductAssortmentId = a.ProductAssortmentId,
                        PickingSector = a.PickingSector,
                        ProductWeight = a.CalculatedWeight ?? 0,
                        ProductWeightCustomer = a.Weight ?? 0,
                        ProductBarCode = a.BarCode,
                        ProductExternalCode = a.ExternalCode,
                        ProductBarInternalCode = a.BarCodeInternal,
                        ReceptionQuantity = a.ReceiptQuantity ?? 0,
                        ReceptionReserveQuantity = a.ReceiptReserveQuantity ?? 0,
                        ProductStockRatio = a.StockRatio ?? 0,
                        ProductHaveLot = a.LotManaged == 1,
                        ProductCategory = a.CategoryTypeCode,
                        ProductBillingType = a.ProductBillingTypeId,
                        Locations = [],
                    };
                    dict[dictKey] = line;
                }
                if (!string.IsNullOrEmpty(a.Code))
                {
                    line.Locations.Add(new LocationMobileEntity
                    {
                        Code = a.Code,
                        Full = a.Full ?? 0,
                        Reserve = a.Reserve ?? 0,
                        Sector = a.Sector,
                        Quantity = a.Quantity ?? 0,
                        Type = a.Type,
                        ProductLotId = a.ProductLotId ?? 0
                    });
                }
            }

            return new SupplierOrderRetailResult
            {
                Comment = supplierOrderComment,
                Lines = dict.Values.ToList()
            };
        }

        private async Task<List<IdentificationOrderResult>> GetSupplierOrdersAsync(IdentificationOrderQuery query, int customerid, CancellationToken token)
        {
            var productCode = await toolService.GetProductCodeAsync(customerid, query.ProductsCodes[0], token);
            if (string.IsNullOrEmpty(productCode))
            {
                await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductAnomaly, token);
            }
            IdentificationOrderQuery idenfitificationDynamicEntity = new IdentificationOrderQuery();
            idenfitificationDynamicEntity.OrderNumber = "DCF_" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

            string sqlQuery = IdentificationOrderQueries.BuildIdentificationOrderQuery(idenfitificationDynamicEntity, customerid);
            List<IdentificationOrderEFQueryResult> sqlResult = await repository.GetSqlQuery<IdentificationOrderEFQueryResult>(sqlQuery).ToListAsync(token);
            List<IdentificationOrderResult> result = sqlResult.Adapt<List<IdentificationOrderResult>>();

            if (result == null || result.Count == 0)
            {
                await CreateSupplierOrderAsync(idenfitificationDynamicEntity, customerid, token);
                await UpdateCommandeFournisseurStateAsync(customerid, idenfitificationDynamicEntity.OrderNumber, "30", token);
                await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = customerid,
                    OrderNumber = idenfitificationDynamicEntity.OrderNumber,
                    EventCode = "10",
                    Login = "DCF",
                    Comment = string.Empty,
                    OrderState = "30"
                }, token);

                sqlQuery = IdentificationOrderQueries.BuildIdentificationOrderQuery(idenfitificationDynamicEntity, customerid);
                sqlResult = await repository.GetSqlQuery<IdentificationOrderEFQueryResult>(sqlQuery).ToListAsync(token);
                result = sqlResult.Adapt<List<IdentificationOrderResult>>();
            }
            if (!await ExistDynamicCommandeFournisseurLineAsync(customerid, idenfitificationDynamicEntity.OrderNumber, productCode, token))
            {
                await CreateSupplierOrderRetailAsync(customerid, idenfitificationDynamicEntity.OrderNumber, productCode, token);
            }
            await repository.SaveChangesAsync(token);
            return result;
        }
        private async Task CreateSupplierOrderAsync(IdentificationOrderQuery query, int customerId, CancellationToken token)
        {
            SupplierOrder supplierOrder = new()
            {
                CustomerId = customerId,
                OrderNumber = query.OrderNumber,
                OrderNumberMother = query.OrderNumber,
                SupplierName = "Unkown",
                State = "10",
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
            };
            await repository.AddAsync<SupplierOrder>(supplierOrder, saveChanges: false, cancellationToken: token);
        }
        private async Task UpdateCommandeFournisseurStateAsync(int customerId, string orderNumber, string state, CancellationToken token)
        {
            SupplierOrder? supplierOrder = await repository.GetQuery<SupplierOrder>().FirstOrDefaultAsync(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber, token);
            if(supplierOrder != null)
            {
                supplierOrder.State = state;
                supplierOrder.UpdatedDate = DateTime.Now;
                await repository.UpdateAsync<SupplierOrder>(supplierOrder, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<bool> ExistDynamicCommandeFournisseurLineAsync(int customerId, string orderNumber, string productCode, CancellationToken token)
        {
            string? orNumber = await repository.GetQuery<SupplierOrderRetail>().Where(x => x.OrderNumber == orderNumber && x.CustomerId == customerId && x.ProductCode == productCode).Select(x => x.OrderNumber).FirstOrDefaultAsync(token);
            return !string.IsNullOrEmpty(orNumber);
        }
        private async Task CreateSupplierOrderRetailAsync(int customerId, string orderNumber, string code, CancellationToken token)
        {

            SupplierOrderRetail supplierOrderRetail = new SupplierOrderRetail
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                ProductCode = code,
                UpdatedDate = DateTime.Now,
                DockingQuantity = 0
            };
            await repository.AddAsync<SupplierOrderRetail>(supplierOrderRetail, saveChanges: false, cancellationToken: token);
        }
        private async Task UpdateArrivalRetailStatusAsync(int arrivalRetailId, int status, CancellationToken token)
        {
            SupplierArrivalRetail? supplierArrivalRetail = await repository.GetQuery<SupplierArrivalRetail>().FirstOrDefaultAsync(x=>x.SupplierArrivalRetailId == arrivalRetailId, token);
            if(supplierArrivalRetail != null)
            {
                supplierArrivalRetail.State = status;
                supplierArrivalRetail.ActionDate = DateTime.Now;
                await repository.UpdateAsync<SupplierArrivalRetail>(supplierArrivalRetail, saveChanges: true, cancellationToken: token);
            }
        }
        public async Task<bool> CloseCommandeFournisseurAsync(CloseIdentificationOrderQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            Guid customerGuid = userContext.CustomerGuid;
            string login = userContext.UserFullName;
            string mailRecipient = await globalService.GetParameterValueAsync(customerId, "mail_commande_fournisseur", token);
            CloseIdentificationOrderRequest closeIdentificationOrderRequest = new CloseIdentificationOrderRequest
            {
                CustomerId = customerId,
                CustomerGuid = customerGuid,
                OrderNumber = query.OrderNumber,
                Login = login,
                MailRecipient = mailRecipient,
                DeliveryNote = query.DeliveryNote,
                DeliveryOrderState = query.DeliveryOrderState,
            };
            await CloseCommandeFournisseurAsync(closeIdentificationOrderRequest, token);
            return true;
        }
        private async Task CloseCommandeFournisseurAsync(CloseIdentificationOrderRequest closeRequest, CancellationToken token)
        {
            int groupNumber = await GetOrderingGroupNumberAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token);
            if(groupNumber > 0)
            {
                List<OrderingGroupPack> orderingGroup = await GetOrderingGroupPacksAsync(groupNumber, token);
                if(orderingGroup.Count > 0)
                {
                    Dictionary<string, string> errorParams = new()
                    {
                        { "{orderGroupPackId}", orderingGroup[0].OrderingGroupPackId.ToString(CultureInfo.InvariantCulture) },
                    };
                    await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClosingSupplierOrderIsNotPossible, errorParams, token);
                }
            }
            await CloseCommandeFournisseurMainAsync(closeRequest, token);
            if (groupNumber > 0)
            {
                await CleanEnsembleAsync(groupNumber, token);
            }
            await repository.SaveChangesAsync(token);
        }
        private async Task<int> GetOrderingGroupNumberAsync(int customerId, string orderNumber, CancellationToken token)
        {
            int groupNumber = await repository.GetQuery<SupplierOrder>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber).Select(x=>x.OrderingGroupNumber).FirstOrDefaultAsync(token) ?? 0;
            return groupNumber;
        }
        private async Task<List<OrderingGroupPack>> GetOrderingGroupPacksAsync(int groupNumber, CancellationToken token)
        {
            return await repository.GetQuery<OrderingGroupPack>().Where(x=>x.GroupNumber == groupNumber).ToListAsync(token);
        }
        private async Task CloseCommandeFournisseurMainAsync(CloseIdentificationOrderRequest closeRequest, CancellationToken token)
        {
            int orderingGroupNumber = await GetOrderingGroupNumberAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token);
            if (orderingGroupNumber > 0)
            {
                List<OrderingGroup> orderingGroups = await GetOrderingGroupsAsync(orderingGroupNumber, token);
                
                foreach (OrderingGroup orderingGroup in orderingGroups)
                {
                    if (orderingGroup.EventSource == closeRequest.OrderNumber)
                    {
                        await ValidateSupplierOrderRetailQuantityAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderingGroup.ProductCode, orderingGroup.QuantityPicking, token);
                        if(orderingGroup.QuantityPicking > 0)
                        {
                            await UpdateProductReceiptQuantityAsync(closeRequest.CustomerId, orderingGroup.ProductCode, orderingGroup.QuantityPicking * -1, token);
                        }
                    }
                    else if (("," + orderingGroup.EventSource + ",").IndexOf("," + closeRequest.OrderNumber + ",", StringComparison.Ordinal) > -1)
                    {
                        int currentQuantity = await GetSupplierOrderRetailQuantityAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderingGroup.ProductCode, token);
                        if (orderingGroup.QuantityPicking < 0)
                        {
                            await ValidateSupplierOrderRetailQuantityAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderingGroup.ProductCode, orderingGroup.QuantityPicking, token);
                            await UpdateOrderingGroupQuantityAsync(orderingGroupNumber, orderingGroup.ProductCode, 0, token);
                        }
                        else if(orderingGroup.QuantityPicking > 0)
                        {
                            if(orderingGroup.QuantityPicking <= currentQuantity)
                            {
                                await ValidateSupplierOrderRetailQuantityAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderingGroup.ProductCode, orderingGroup.QuantityPicking, token);
                                await UpdateOrderingGroupQuantityAsync(orderingGroupNumber, orderingGroup.ProductCode, 0, token);
                                await UpdateProductReceiptQuantityAsync(closeRequest.CustomerId, orderingGroup.ProductCode, orderingGroup.QuantityPicking * -1, token);
                            }
                            else
                            {
                                await ValidateSupplierOrderRetailQuantityAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderingGroup.ProductCode, currentQuantity, token);
                                await UpdateOrderingGroupQuantityAsync(orderingGroupNumber, orderingGroup.ProductCode, orderingGroup.QuantityPicking - currentQuantity, token);
                                await UpdateProductReceiptQuantityAsync(closeRequest.CustomerId, orderingGroup.ProductCode, (orderingGroup.QuantityPicking - currentQuantity) * -1, token);
                            }
                        }
                    }
                }
            }
            string generateSupplierOrderExceed = await globalService.GetParameterValueAsync(closeRequest.CustomerId, "generation_cf_excedent", token);
            if (generateSupplierOrderExceed == "1" && !await CommandeFournisseurIsValidAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token))
            {
                SupplierOrder? supplierOrder = await repository.GetQuery<SupplierOrder>().Where(x => x.CustomerId == closeRequest.CustomerId && x.OrderNumber == closeRequest.OrderNumber).FirstOrDefaultAsync(token);
                if (supplierOrder != null && !string.IsNullOrEmpty(supplierOrder.OrderNumberMother))
                {
                    int supplierOrderCount = await GetSupplierOrderCountAsync(closeRequest.CustomerId, supplierOrder.OrderNumberMother, token);
                    SupplierOrder supplierorderExceed = new()
                    {
                        CreatedDate = DateTime.Now,
                        CustomerId = supplierOrder.CustomerId,
                        OrderNumber = supplierOrder.OrderNumberMother + "-" + supplierOrderCount.ToString(CultureInfo.InvariantCulture),
                        OrderNumberMother = supplierOrder.OrderNumberMother,
                        State = "10",
                        SupplierName = supplierOrder.SupplierName,
                        UpdatedDate = DateTime.Now,
                    };
                    await repository.AddAsync(supplierorderExceed, saveChanges: false, cancellationToken: token);

                    var supplierOrdersRetails = await GetSupplierOrdersRetailsAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token);
                    foreach (LigneCommandeFournisseurEntity ligneCommandeFournisseurEntity in supplierOrdersRetails.Adapt<List<LigneCommandeFournisseurEntity>>())
                    {
                        if (ligneCommandeFournisseurEntity.Quantity > 0)
                        {
                            SupplierOrderRetail? updateOrderRetail = await repository.GetQuery<SupplierOrderRetail>().Where(x => x.CustomerId == closeRequest.CustomerId && x.OrderNumber == closeRequest.OrderNumber && x.ProductCode == ligneCommandeFournisseurEntity.ProductCode).FirstOrDefaultAsync(token);
                            if(updateOrderRetail != null)
                            {
                                updateOrderRetail.InitialQuantity = ligneCommandeFournisseurEntity.CurrentQuantity;
                                await repository.UpdateAsync(updateOrderRetail, saveChanges: false, cancellationToken: token);
                                SupplierOrderRetail createOrderRetail = new SupplierOrderRetail
                                {
                                    CustomerId = supplierOrder.CustomerId,
                                    OrderNumber = supplierOrder.OrderNumber,
                                    ProductCode = updateOrderRetail.ProductCode,
                                    InitialQuantity = ligneCommandeFournisseurEntity.Quantity,
                                    SequentialNumber = updateOrderRetail.SequentialNumber,
                                    UpdatedDate = DateTime.Now
                                };
                                await repository.AddAsync(createOrderRetail, saveChanges: false, cancellationToken: token);
                            }
                        }
                    }
                }
            }
            if (await CommandeFournisseurIsValidAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token))
            {
                await UpdateCommandeFournisseurStateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, "30", token);
                await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = closeRequest.CustomerId,
                    OrderNumber = closeRequest.OrderNumber,
                    EventCode = "20",
                    Login = closeRequest.Login,
                    Comment = string.Empty,
                    OrderState = "30"
                }, token);
            }
            else
            {
                await UpdateCommandeFournisseurStateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, "21", token);
                await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = closeRequest.CustomerId,
                    OrderNumber = closeRequest.OrderNumber,
                    EventCode = "20",
                    Login = closeRequest.Login,
                    Comment = string.Empty,
                    OrderState = "21"
                }, token);
            }
            await UpdateDeliveryNoteStateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, closeRequest.DeliveryNote, closeRequest.DeliveryOrderState, token);

            if (orderingGroupNumber > 0 || await OrderingGroupFinishedAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token))
            {
                DateTime? lastOrderedDate = await GetLastOrderedDateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token);
                if (lastOrderedDate != null)
                {
                    await UpdateSupplierOrderOrderedDateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, lastOrderedDate.Value, token);
                }
                if (await CommandeFournisseurIsValidAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token))
                {
                    await UpdateCommandeFournisseurStateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, "40", token);
                    await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                    {
                        CustomerId = closeRequest.CustomerId,
                        OrderNumber = closeRequest.OrderNumber,
                        EventCode = "20",
                        Login = closeRequest.Login,
                        Comment = string.Empty,
                        OrderState = "40"
                    }, token);
                }
                else
                {
                    await UpdateCommandeFournisseurStateAsync(closeRequest.CustomerId, closeRequest.OrderNumber, "31", token);
                    await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                    {
                        CustomerId = closeRequest.CustomerId,
                        OrderNumber = closeRequest.OrderNumber,
                        EventCode = "20",
                        Login = closeRequest.Login,
                        Comment = string.Empty,
                        OrderState = "31"
                    }, token);
                }
            }

            List<string> orderNumbersBurstDocking = await GetOrderNumbersBurstDockingAsync(closeRequest.CustomerId, closeRequest.OrderNumber, token);
            if (orderNumbersBurstDocking.Count > 0)
            {
                int warehouseId = await GetWarehouseForCustomerAsync(closeRequest.CustomerId, token);
                var generateDocumentLancement = await globalService.GetParameterValueAsync(closeRequest.CustomerId, "generate_document_lancement", token);

                foreach (string orderNumberBurstDocking in orderNumbersBurstDocking)
                {
                    bool orderValidate = true;
                    if (await OrderNumberBurstDockingIsCompletedAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderNumberBurstDocking, token))
                    {
                        SqlBuilder orderLineBuilder = IdentificationOrderQueries.SQL_ORDER_LINES_GET(closeRequest.CustomerId, orderNumberBurstDocking);
                        string orderLineSql = orderLineBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
                        List<OrderLineDtoEFQueryResult> orderLineResults = await repository.GetSqlQuery<OrderLineDtoEFQueryResult>(orderLineSql, orderLineBuilder.GetMySqlParams()).ToListAsync(token);
                        
                        List<BurstRetailResult> burstRetailEntities = [];
                        foreach (GetOrdersResult.OrderLineResult orderRetailLineEntity in orderLineResults.Adapt<List<GetOrdersResult.OrderLineResult>>())
                        {
                            ProductEntity? product = await returnService.ToolsGetProductRetailAsync(closeRequest.CustomerId, orderRetailLineEntity.Code, token);
                            SqlBuilder locationBuilder = IdentificationOrderQueries.SQL_LOCATION_GET(closeRequest.CustomerId, orderRetailLineEntity.Code);
                            string locationSql = locationBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
                            List<LocaltionEFQueryResult> LocationsResults = await repository.GetSqlQuery<LocaltionEFQueryResult>(locationSql, locationBuilder.GetMySqlParams()).ToListAsync(token);

                            for (int i = 1; i <= orderRetailLineEntity.ReservedQuantity; i++)
                            {
                                LocaltionEFQueryResult locationEntity = new();
                                LocationMobileResult locationntity = new();

                                if (LocationsResults.Count > 0)
                                {
                                    foreach (LocaltionEFQueryResult locationMobileEntity in LocationsResults)
                                    {
                                        if (locationMobileEntity.ZoneDynamicId == 0 && locationMobileEntity.Reserve == 0 && (locationMobileEntity.Quantity - locationMobileEntity.ReservedQuantity) > 0)
                                        {
                                            locationEntity = locationMobileEntity;
                                            break;
                                        }
                                    }
                                    if (locationEntity == null)
                                    {
                                        foreach (LocaltionEFQueryResult locationMobileEntity in LocationsResults)
                                        {
                                            if (locationMobileEntity.Reserve == 0 && (locationMobileEntity.Quantity - locationMobileEntity.ReservedQuantity) > 0)
                                            {
                                                locationEntity = locationMobileEntity;
                                                break;
                                            }
                                        }
                                    }

                                    if (locationEntity == null)
                                    {
                                        burstRetailEntities = [];
                                        break;
                                    }
                                    else if(product != null)
                                    {
                                        BurstRetailResult burstRetailEntity = new()
                                        {
                                            ProductCode = product.ProductCode,
                                            BarCode = product.BarCode,
                                            ExternalCode = product.ProductCodeExternal,
                                            BarCodeInternal = product.BarCodeInternal,
                                            ProcessType = "3",
                                            OrderNumber = orderNumberBurstDocking,
                                            Location = locationEntity.Adapt(locationntity)
                                        };
                                        burstRetailEntity.Location.ReservedQuantity += 1;
                                        burstRetailEntities.Add(burstRetailEntity);
                                    }
                                }
                                else
                                {
                                    burstRetailEntities = [];
                                    break;
                                }
                            }
                        }
                        if (burstRetailEntities != null)
                        {
                            foreach (BurstRetailResult burstRetailEntity in burstRetailEntities)
                            {
                                await UpdateLocationQuantityAsync(burstRetailEntity.Location, token);
                                bool isDoubloon = await IsDoubloonAsync(burstRetailEntity, closeRequest.CustomerId, warehouseId, token);
                                CreateBurstGlobalRequest createBurst = new CreateBurstGlobalRequest
                                {
                                    WarehouseId = warehouseId,
                                    BurstRetailEntity = burstRetailEntity,
                                    IsDoubloon = isDoubloon,
                                    CustomerId = closeRequest.CustomerId,
                                    BurstGlobalGroupId = 0,
                                    PickingBlocked = 0,
                                    Login = closeRequest.Login
                                };
                                await CreateBurstGlobalAsync(createBurst, token);
                            }
                            await UpdateOrderRetailStateAsync(closeRequest.CustomerId, orderNumberBurstDocking, 1, token);
                            await UpdateExpeditedSortStateAsync(closeRequest.CustomerId, orderNumberBurstDocking, 0, token);
                            await quickAccessService.UpdateOrderStateAsync(closeRequest.CustomerId, orderNumberBurstDocking, "101", token);
                            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = orderNumberBurstDocking, EventCode = "20", Comment = "Lancement rafale crossdocking", OrderState = "101", LockCode = "0" }, false, token);

                            int currentInvoiceNumber = 0;

                            if (await globalService.GetParameterValueAsync(closeRequest.CustomerId, "gestion_num_facture", token) == "1")
                            {
                                bool invoiceConnectionIsOutOfMainTransaction = await globalService.GetParameterValueAsync(closeRequest.CustomerId, "INVOICE_COUNTER_OUT_OF_TRANSAC", token) == "1";
                                string enseigne = await GetEnseigneOrderAsync(closeRequest.CustomerId, orderNumberBurstDocking, token);
                                int idInvoiceNumber = await GetIdInvoiceNumberAsync(closeRequest.CustomerId, enseigne, token);
                                currentInvoiceNumber = await GetCurrentInvoiceNumberAsync(closeRequest.CustomerId, idInvoiceNumber, invoiceConnectionIsOutOfMainTransaction, token);
                                currentInvoiceNumber++;
                                await UpdateOrderInvoiceNumberAsync(closeRequest.CustomerId, orderNumberBurstDocking, currentInvoiceNumber, token);
                                await UpdateCurrentInvoiceNumberAsync(closeRequest.CustomerId, idInvoiceNumber, currentInvoiceNumber, token);
                            }
                            else
                            {
                                currentInvoiceNumber = await GetOrderInvoiceNumberAsync(closeRequest.CustomerId, orderNumberBurstDocking, token);
                            }
                            if (generateDocumentLancement == "1")
                            {
                                bool invoiceInternationalBlocked = await globalService.GetParameterValueAsync(closeRequest.CustomerId, "blocage_facture_international", token) == "1";
                                var request = new GenerateOrderDocumentRequest
                                {
                                    CustomerId = closeRequest.CustomerId,
                                    CustomerGuid = closeRequest.CustomerGuid,
                                    OrderNumberBurstDocking = orderNumberBurstDocking,
                                    InvoiceInternationalBlocked = invoiceInternationalBlocked,
                                    InvoiceParameters = [currentInvoiceNumber.ToString(CultureInfo.InvariantCulture)],
                                    DeliveryNoteParameters = ["NC", "NC"],
                                    ReturnNoteParameters = []
                                };
                                await GenerateOrderDocumentAsync(request, token);
                            }
                            await UpdateReservedQuantityAsync(closeRequest.CustomerId, orderNumberBurstDocking, token);
                        }
                        else
                        {
                            orderValidate = false;
                        }
                    }
                    else
                    {
                        orderValidate = false;
                    }
                    if (!orderValidate)
                    {
                        await CancelBurstDockingAsync(closeRequest.CustomerId, closeRequest.OrderNumber, orderNumberBurstDocking, token);
                        await quickAccessService.UpdateOrderStateAsync(closeRequest.CustomerId, orderNumberBurstDocking, "10", token);
                        await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand { OrderNumber = orderNumberBurstDocking, EventCode = "20", Comment = "Annulation crossdocking commande fournisseur incomplète", OrderState = "10", LockCode = "0" }, false, token);
                    }
                }
            }
            if (!string.IsNullOrEmpty(closeRequest.MailRecipient))
            {
                await SendMailAsync(closeRequest.CustomerId, closeRequest.OrderNumber);
            }
        }
        private async Task<List<OrderingGroup>> GetOrderingGroupsAsync(int orderingGroupNumber, CancellationToken token)
        {
            return await repository.GetQuery<OrderingGroup>().Where(x=>x.GroupNumber == orderingGroupNumber).ToListAsync(token);
        }
        private async Task ValidateSupplierOrderRetailQuantityAsync(int customerId, string orderNumber, string code, int quantity, CancellationToken token)
        {
            SupplierOrderRetail? supplierOrderRetail = await repository.GetQuery<SupplierOrderRetail>().FirstOrDefaultAsync(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber && x.ProductCode == code, token);
            if(supplierOrderRetail != null)
            {
                supplierOrderRetail.CurrentQuantity = supplierOrderRetail.InitialQuantity - quantity;
                await repository.UpdateAsync<SupplierOrderRetail>(supplierOrderRetail, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task UpdateProductReceiptQuantityAsync(int customerId, string code, int quantity, CancellationToken token)
        {
            Product? product = await repository.GetQuery<Product>().FirstOrDefaultAsync(x=>x.CustomerId == customerId && x.ProductCode == code, token);
            if(product != null)
            {
                quantity = quantity < 0 ? quantity : 0;
                product.ReceiptQuantity = (product.ReceiptQuantity > 0 ? product.ReceiptQuantity : 0) + quantity;
                await repository.UpdateAsync<Product>(product, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<int> GetSupplierOrderRetailQuantityAsync(int customerId, string orderNumber, string code, CancellationToken token)
        {
            return await repository.GetQuery<SupplierOrderRetail>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber && x.ProductCode == code).Select(x=>x.CurrentQuantity).FirstOrDefaultAsync(token);
        }
        private async Task UpdateOrderingGroupQuantityAsync(int orderingGroupNumber, string code, int quantityPicking, CancellationToken token)
        {
            OrderingGroup? orderingGroup = await repository.GetQuery<OrderingGroup>().FirstOrDefaultAsync(x=>x.GroupNumber == orderingGroupNumber && x.ProductCode == code, token);
            if(orderingGroup != null)
            {
                orderingGroup.QuantityPicking = quantityPicking;
                await repository.UpdateAsync<OrderingGroup>(orderingGroup, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<bool> CommandeFournisseurIsValidAsync(int customerId, string orderNumber, CancellationToken token)
        {
            SupplierOrderRetail? supplierOrderRetail = await repository.GetQuery<SupplierOrderRetail>().FirstOrDefaultAsync(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber && x.InitialQuantity != x.CurrentQuantity, token);
            return supplierOrderRetail == null;
        }
        private async Task UpdateDeliveryNoteStateAsync(int customerId, string orderNumber, string deliveryNote, int deliveryOrderState, CancellationToken token)
        {
            var supplierOrder = await repository.GetQuery<SupplierOrder>().FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, token);

            if (supplierOrder != null)
            {
                supplierOrder.DeliveryOrderNumber = deliveryNote;
                supplierOrder.DeliveryOrderState = deliveryOrderState;

                await repository.UpdateAsync(supplierOrder, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<bool> OrderingGroupFinishedAsync(int customerId, string orderNumber, CancellationToken token)
        {
            var value = await repository.GetQuery<OrderingGroup>().Where(x => x.CustomerId == customerId && x.EventSource == orderNumber)
                            .Select(x => (int?)(x.QuantityPicking + x.QuantityReserve))
                            .FirstOrDefaultAsync(token);
            return value == null || value == 0;

        }
        private async Task<DateTime?> GetLastOrderedDateAsync(int customerId, string orderNumber, CancellationToken token)
        {
            var value = await repository.GetQuery<StockEvent>()
                            .Where(x => x.CustomerId == customerId && x.MovementId == orderNumber)
                            .OrderByDescending(x => x.StockEventId)
                            .Select(x => x.Date + " " + x.Time)
                            .FirstOrDefaultAsync(token);
            if (!string.IsNullOrEmpty(value))
            {
                return DateTime.ParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }
            return null;
        }
        private async Task UpdateSupplierOrderOrderedDateAsync(int customerId, string orderNumber, DateTime lastOrderedDate, CancellationToken token)
        {
            var supplierOrder = await repository.GetQuery<SupplierOrder>().FirstOrDefaultAsync(x => x.CustomerId == customerId && x.OrderNumber == orderNumber, token);
            if (supplierOrder != null)
            {
                supplierOrder.OrderedDate = lastOrderedDate;
                await repository.UpdateAsync(supplierOrder, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<List<string>> GetOrderNumbersBurstDockingAsync(int customerId, string orderNumber, CancellationToken token)
        {
            return await repository.GetQuery<BurstDocking>().Where(x=>x.CustomerId == customerId && x.SupplyOrderNumber == orderNumber).GroupBy(x=>x.OrderNumber).Select(x => x.Key).ToListAsync(token);
        }
        private async Task<int> GetWarehouseForCustomerAsync(int customerId, CancellationToken token)
        {
            return await repository.GetQuery<Customer>().Where(x=>x.CustomerId == customerId).Select(x=>x.WarehouseId).FirstOrDefaultAsync(token);
        }
        private async Task<bool> OrderNumberBurstDockingIsCompletedAsync(int customerId, string supplyOrderNumber, string orderNumber, CancellationToken token)
        {
            bool exists = await repository.GetQuery<BurstDocking>()
                                .AnyAsync(x => x.CustomerId == customerId
                                && x.SupplyOrderNumber == supplyOrderNumber
                                && x.OrderNumber == orderNumber
                                && x.State == 0,
                               token);
            return !exists;
        }
        private async Task UpdateLocationQuantityAsync(LocationMobileResult location, CancellationToken token)
        {
            Location? loc = await repository.GetQuery<Location>().Where(x=>x.LocationId == location.LocationId).FirstOrDefaultAsync(token);
            if(loc != null)
            {
                loc.ReservedQuantity = location.ReservedQuantity;
                await repository.UpdateAsync<Location>(loc, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<bool> IsDoubloonAsync(BurstRetailResult burstRetailEntity, int customerId, int warehouseId, CancellationToken token)
        {
            string sqlQuery = IdentificationOrderQueries.SQL_BURST_GLOBAL_IS_DOUBLOON_GET;
            return await repository.GetSqlQuery<SupplierOrderDetailEFQueryResult>(sqlQuery,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("WarehouseId", warehouseId),
                    new MySqlParameter("ProductCode", burstRetailEntity.ProductCode)
                ).AnyAsync(token);
        }
        private async Task CreateBurstGlobalAsync(CreateBurstGlobalRequest createRequest, CancellationToken token)
        {
            BurstGlobal burstglobal = new()
            {
                CustomerId = createRequest.CustomerId,
                ProductCode = createRequest.BurstRetailEntity.ProductCode,
                BarCode = createRequest.BurstRetailEntity.BarCode,
                ExternalCode = createRequest.BurstRetailEntity.ExternalCode,
                BarCodeInternal = createRequest.BurstRetailEntity.BarCodeInternal,
                ProcessType = int.Parse(createRequest.BurstRetailEntity.ProcessType, CultureInfo.InvariantCulture),
                Doubloon = Convert.ToInt32(createRequest.IsDoubloon),
                CreatedDate = DateTime.Now,
                State = 0,
                LocationId = createRequest.BurstRetailEntity.LocationId,
                OrderNumber = createRequest.BurstRetailEntity.OrderNumber,
                WarehouseId = createRequest.WarehouseId,
                DeferredPreparation = createRequest.BurstRetailEntity.DeferredPreparation,
                BurstGlobalGroupId = createRequest.BurstGlobalGroupId,
                PickingBlocked = (short)createRequest.PickingBlocked,
                Priority = createRequest.BurstRetailEntity.Priority
            };
            await repository.AddAsync<BurstGlobal>(burstglobal, saveChanges: false, token);
            if (burstglobal.ProcessType == 9)
            {
                await DoTraceAsync(
                new TracingGenericResult
                {
                    Type = TracingType.CreateBurstGlobalInAnomaly,
                    CustomerId = burstglobal.CustomerId,
                    EntityId = burstglobal.BurstGlobalId.ToString(CultureInfo.InvariantCulture),
                    EntityFieldName = "BurstGlobalId",
                    TracingText = $"customerId = {burstglobal.CustomerId}, ProductCode = {burstglobal.ProductCode},"
                                + $" userLogin = {createRequest.Login}, locationId = {burstglobal.LocationId}, processType = {burstglobal.ProcessType}"
                                + $" burstGlobalId ={burstglobal.BurstGlobalId}, burstGlobalGroupId = {burstglobal.BurstGlobalGroupId}"
                }, token);
            }
        }
        public async Task DoTraceAsync(TracingGenericResult tracingGenericResult, CancellationToken token)
        {
            int tracingGenericTypeId = await (from t in repository.GetQuery<TracingGenericType>()
                                            where t.Code == tracingGenericResult.Code
                                                  && (t.Activation == 2 ||
                                                      (t.Activation == 1 &&
                                                       repository.GetQuery<TracingGenericCustomer>()
                                                           .Any(c => c.TracingGenericTypeId == t.TracingGenericTypeId &&
                                                                     c.CustomerId == tracingGenericResult.CustomerId)))
                                            select t.TracingGenericTypeId).FirstOrDefaultAsync(token);
            if (tracingGenericTypeId == 0) return;

            var tracingGeneric = new TracingGeneric
            {
                TracingGenericTypeId = tracingGenericTypeId,
                CustomerId = tracingGenericResult.CustomerId,
                EntityId = tracingGenericResult.EntityId,
                EntityFieldName = tracingGenericResult.EntityFieldName,
                StackTrace = tracingGenericResult.StackTrace,
                TracingText = tracingGenericResult.TracingText,
                Login = tracingGenericResult.Login,
                Environment = tracingGenericResult.Environment
            };
            await repository.AddAsync(tracingGeneric, cancellationToken: token);
        }
        private async Task UpdateOrderRetailStateAsync(int customerId, string orderNumberBurstDocking, int state, CancellationToken token)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumberBurstDocking).FirstOrDefaultAsync(token);
            if(orderLine != null)
            {
                orderLine.Preparation = state;
                await repository.UpdateAsync<OrderLine>(orderLine, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task UpdateExpeditedSortStateAsync(int customerId, string orderNumberBurstDocking, int state, CancellationToken token)
        {
            Order? order = await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumberBurstDocking).FirstOrDefaultAsync(token);
            if(order != null)
            {
                order.SortShipmentBlock = state;
                await repository.UpdateAsync<Order>(order, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<int> GetOrderInvoiceNumberAsync(int customerId, string orderNumberBurstDocking, CancellationToken token)
        {
            return await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumberBurstDocking).Select(x=>x.CustomerBillNumber).FirstOrDefaultAsync(token) ?? 0;
        }
        private async Task UpdateReservedQuantityAsync(int customerId, string orderNumberBurstDocking, CancellationToken token)
        {
            OrderLine? orderLine = await repository.GetQuery<OrderLine>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumberBurstDocking).FirstOrDefaultAsync(token);
            if(orderLine != null)
            {
                //orderLine.CurrentQuantity = // code not available
                await repository.UpdateAsync<OrderLine>(orderLine, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task CancelBurstDockingAsync(int customerId, string orderNumber, string orderNumberBurstDocking, CancellationToken token)
        {
            BurstDocking? burstDocking = await repository.GetQuery<BurstDocking>().Where(x=>x.CustomerId == customerId && x.SupplyOrderNumber == orderNumber && x.OrderNumber == orderNumberBurstDocking).FirstOrDefaultAsync(token);
            if(burstDocking != null)
            {
                burstDocking.State = 3;
                await repository.UpdateAsync(burstDocking, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task SendMailAsync(int customerId, string orderNumber)
        {
            List<MailClotureResult> MailClotureEntities = await GetMailClotureAttachmentContentsAsync(customerId, orderNumber);
            StringBuilder sb = new();
            sb.AppendLine("Numero de Commande;Nom Fournisseur;Code Produit;Quantite initiale;Quantite;Etat;");

            foreach (MailClotureResult entity in MailClotureEntities)
            {
                sb.AppendLine(CultureInfo.InvariantCulture, $"{entity.OrderNumber};{entity.SupplierName};{entity.ProductCode};{entity.InitialQuantity};{entity.CurrentQuantity};{entity.State};");
            }
            byte[] fileBytes = Encoding.Default.GetBytes(sb.ToString());
            var stream = new MemoryStream(fileBytes);
            MailRequest mailRequest = new()
            {
                ToEmails = ["recipient@crosslog.fr"],
                CCEmails = ["service.client@crosslog.fr"],
                Subject = $"[Cloture de la CF : {orderNumber}] La commande fournisseur {orderNumber} est cloturée",
                Body = $@"
                        Bonjour,<br><br>
                        Nous vous informons de la cloture de la commande fournisseur {orderNumber}<br><br>
                        Les détails de cette commande fournisseur sont dans le document joint.<br><br>
                        Cordialement<br>support@crosslog.com<br><br><br>
                        Avertissement : ce mail est généré automatiquement. Merci de ne pas y répondre. 
                        Pour tout renseignement veuillez contacter votre responsable de compte",
                Attachments = [ new FormFile(stream, 0, fileBytes.Length, "CF", $"CF_{orderNumber}.csv") ]
            };
            await mailService.SendEmailAsync(mailRequest);

        }
        private async Task<List<MailClotureResult>> GetMailClotureAttachmentContentsAsync(int customerId, string orderNumber)
        {
            var builder = IdentificationOrderQueries.SQL_MAIL_CLOTURE_GET(customerId, orderNumber);
            string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            return await repository.GetSqlQuery<MailClotureResult>(sql, builder.GetMySqlParams()).ToListAsync();
        }
        private async Task<int> GetSupplierOrderCountAsync(int customerId, string orderNumberMother, CancellationToken token)
        {
            return await repository.GetQuery<SupplierOrder>().Where(x=>x.CustomerId == customerId && x.OrderNumberMother == orderNumberMother).CountAsync(token);
        }
        private async Task<List<LigneCommandeFournisseurEFQueryResult>> GetSupplierOrdersRetailsAsync(int customerId, string orderNumber, CancellationToken token)
        {
            var builder = IdentificationOrderQueries.SQL_SUPPLIER_ORDER_RETAIL_GET(customerId, orderNumber);
            string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            return await repository.GetSqlQuery<LigneCommandeFournisseurEFQueryResult>(sql, builder.GetMySqlParams())
                                           .ToListAsync(token);
        }
        private async Task<string> GetEnseigneOrderAsync(int customerId, string orderNumberBurstDocking, CancellationToken token)
        {
            return await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumberBurstDocking).Select(x=>x.BrandCode).FirstOrDefaultAsync(token)??"";
        }
        private async Task<int> GetIdInvoiceNumberAsync(int customerId, string enseigne, CancellationToken token)
        {
            return await repository.GetQuery<Brand>().Where(x=>x.CustomerId == customerId && x.Code == enseigne).Select(x=>x.InvoiceCounterId).FirstOrDefaultAsync(token);
        }
        private async Task<int> GetCurrentInvoiceNumberAsync(int customerId, int idInvoiceNumber, bool exclusiveSelect, CancellationToken token)
        {
            var query = repository.GetQuery<InvoiceCounter>()
                    .Where(x => x.CustomerId == customerId && x.InvoiceCounterId == idInvoiceNumber);
            if (exclusiveSelect)
            {
                query = query.TagWith("FOR UPDATE");
            }
            return await query.Select(x => x.Counter).FirstOrDefaultAsync(token);
        }
        private async Task UpdateOrderInvoiceNumberAsync(int customerId, string orderNumber, int currentInvoiceNumber, CancellationToken token)
        {
            Order? order = await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber).FirstOrDefaultAsync(token);
            if(order != null)
            {
                order.CustomerBillNumber = currentInvoiceNumber;
                await repository.UpdateAsync(order, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task UpdateCurrentInvoiceNumberAsync(int customerId, int idInvoiceNumber, int currentInvoiceNumber, CancellationToken token)
        {
            InvoiceCounter? invoiceCounter = await repository.GetQuery<InvoiceCounter>().Where(x=>x.CustomerId == customerId && x.InvoiceCounterId == idInvoiceNumber).FirstOrDefaultAsync(token);
            if (invoiceCounter != null)
            {
                invoiceCounter.Counter = currentInvoiceNumber;
                await repository.UpdateAsync(invoiceCounter, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task GenerateOrderDocumentAsync(GenerateOrderDocumentRequest request, CancellationToken token)
        {
            Result? deliveryNote = null;
            Result? invoice = null;
            Result? returnNote = null;
            Result? commercialOperation = null;
            Result? giftCard = null;

            Order? order = await repository.GetQuery<Order>().Where(x=>x.CustomerId == request.CustomerId && x.OrderNumber == request.OrderNumberBurstDocking).FirstOrDefaultAsync(token);

            List<string> listDeliveryNoteParameters = [request.OrderNumberBurstDocking, request.CustomerId.ToString(CultureInfo.InvariantCulture)];
            listDeliveryNoteParameters.AddRange(request.DeliveryNoteParameters);

            List<string> listInvoiceParameters = [request.OrderNumberBurstDocking, request.CustomerId.ToString(CultureInfo.InvariantCulture)];
            listInvoiceParameters.AddRange(request.InvoiceParameters);

            List<string> listReturnNoteParameters = [request.OrderNumberBurstDocking, request.CustomerId.ToString(CultureInfo.InvariantCulture)];
            listReturnNoteParameters.AddRange(request.ReturnNoteParameters);

            if(order != null)
            {
                if (!string.IsNullOrEmpty(order.MsgGift))
                {
                    giftCard = await quickAccessService.GenerateGiftCardAsync(request.CustomerGuid, request.CustomerId, request.OrderNumberBurstDocking, "GlobalCustomer", token);
                }
                if (await globalService.GetParameterValueAsync(request.CustomerId, "PRIORITY_BILL_TYPE_PARAM", token, orderNature: order.OrderNature.ToString()) == "1")
                {
                    var billTypeValue = await globalService.GetParameterValueAsync(request.CustomerId, "defaut_type_facture", token, orderNature: order.OrderNature.ToString());
                    order.BillType = string.IsNullOrEmpty(billTypeValue) ? (char?)null : billTypeValue[0];
                }
                switch (order.BillType.ToString())
                {
                    case "A":
                    case "0":
                    case "H":
                        deliveryNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "DELIVERY_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listDeliveryNoteParameters], "PDF", token);
                        break;
                    case "B":
                    case "1":
                        invoice = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "INVOICE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listInvoiceParameters], "PDF", token);
                        break;
                    case "7":
                        returnNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "RETURN_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listReturnNoteParameters], "PDF", token);
                        break;
                    case "9":
                    case "4":
                        deliveryNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "DELIVERY_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listDeliveryNoteParameters], "PDF", token);
                        invoice = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "INVOICE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listInvoiceParameters], "PDF", token);
                        break;
                    case "5":
                    case "6":
                    case "E":
                    case "F":
                        deliveryNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "DELIVERY_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listDeliveryNoteParameters], "PDF", token);
                        returnNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "RETURN_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listReturnNoteParameters], "PDF", token);
                        break;
                    case "D":
                    case "8":
                    case "G":
                        deliveryNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "DELIVERY_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listDeliveryNoteParameters], "PDF", token);
                        invoice = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "INVOICE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listInvoiceParameters], "PDF", token);
                        returnNote = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "RETURN_NOTE", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listReturnNoteParameters], "PDF", token);
                        break;
                    case "I":
                        commercialOperation = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "COMMERCIAL_OPERATION", "GlobalCustomer", request.OrderNumberBurstDocking, [.. listDeliveryNoteParameters], "PDF", token);
                        break;
                }
            }
            await DeleteOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, token);
            if (deliveryNote != null && deliveryNote.Data != null)
            {
                await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "DELIVERY_NOTE", (Guid)deliveryNote.Data, 1, token);
            }
            if (!request.InvoiceInternationalBlocked)
            {
                string countryCode = await GetOrderCountryCodeAsync(request.CustomerId, request.OrderNumberBurstDocking, token);
                int europeanCountryCode = await orderService.IsEuropeanCountryCodeAsync(countryCode, token);

                if ((invoice == null || invoice.Data != null) && europeanCountryCode == 0)
                {
                    invoice = await quickAccessService.WsDocumentGenerateCustomerAsync(request.CustomerGuid, request.CustomerId, "INVOICE", "GlobalCustomer", request.OrderNumberBurstDocking, listInvoiceParameters.ToArray(), "PDF", token);
                }

                if (invoice != null && invoice.Data != null)
                {
                    int copies = 1;
                    if (europeanCountryCode == 0)
                    {
                        copies = 3;
                    }
                    await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "INVOICE", (Guid)invoice.Data, copies, token);
                }
            }
            if (returnNote != null && returnNote.Data != null)
            {
                await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "RETURN_NOTE", (Guid)returnNote.Data, 1, token);
            }
            if (commercialOperation != null && commercialOperation.Data != null)
            {
                await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "COMMERCIAL_OPERATION", (Guid)commercialOperation.Data, 1, token);
            }
            List<string?> values = await GetOrderParametersAsync(request.CustomerId, "print_document", request.OrderNumberBurstDocking, token);
            foreach(string value in values)
            {
                Result documentId = await quickAccessService.DownloadAsync(request.CustomerGuid, request.CustomerId, "PDF", request.OrderNumberBurstDocking, value??"", token);
                if (documentId != null && documentId.Data != null)
                {
                    await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "DOWNLOAD_DOCUMENT", (Guid)documentId.Data, 1, token);
                }
            }
            if (await globalService.GetParameterValueAsync(request.CustomerId, "document_dematerialisation", token, orderNature: order?.OrderNature.ToString()) == "1")
            {
                await UpdateOrderdocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, 1, token);
            }
            if (giftCard != null && giftCard.Data != null)
            {
                await CreateOrderDocumentAsync(request.CustomerId, request.OrderNumberBurstDocking, "GIFT_CARD", (Guid)giftCard.Data, 1, token);
            }
        }
        private async Task DeleteOrderDocumentAsync(int customerId, string orderNumber, CancellationToken token)
        {
            OrderDocument? orderDocument = await repository.GetQuery<OrderDocument>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber && x.TemporaryPackId == null).FirstOrDefaultAsync(token);
            if (orderDocument != null)
            {
                await repository.DeleteAsync<OrderDocument>(orderDocument.OrderDocumentId, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task CreateOrderDocumentAsync(int customerId, string orderNumber, string templateCode, object value, int copies, CancellationToken token)
        {
            OrderDocument orderDocument = new OrderDocument
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                DocumentType = templateCode,
                DocumentId = value.ToString()!,
                Copies = copies
            };
            await repository.AddAsync(orderDocument, saveChanges: false, token);
        }
        private async Task<string> GetOrderCountryCodeAsync(int customerId, string orderNumber, CancellationToken token)
        {
            return await repository.GetQuery<DeliveryAddress>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber).Select(x=>x.Country).FirstOrDefaultAsync(token)??"";
        }
        private async Task<List<string?>> GetOrderParametersAsync(int customerId, string parameterName, string orderNumber, CancellationToken token)
        {
            return await repository.GetQuery<OrderParameter>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber && x.ParameterName == parameterName).Select(x => x.ParameterValue).ToListAsync(token);
        }
        private async Task UpdateOrderdocumentAsync(int customerId, string orderNumber, int copies, CancellationToken token)
        {
            var orderDocument = await repository.GetQuery<OrderDocument>().FirstOrDefaultAsync(o => o.CustomerId == customerId && o.OrderNumber == orderNumber, token);
            if (orderDocument != null)
            {
                orderDocument.Copies = copies;
                await repository.UpdateAsync(orderDocument, saveChanges: false, cancellationToken: token);
            }
        }
        private async Task<List<string>> GetProductCodesAsync(int customerId, List<string> productCodes, CancellationToken token)
        {
            List<string> codes = [];
            foreach (var code in productCodes)
            {
                string productCode = await toolService.GetProductCodeAsync(customerId, code, token);
                codes.Add(productCode);
            }
            return codes;
        }
        private async Task CleanEnsembleAsync(int groupNumber, CancellationToken token)
        {
            OrderingGroup? orderingGroup = await repository.GetQuery<OrderingGroup>().Where(x=>x.GroupNumber == groupNumber).FirstOrDefaultAsync(token);
            if(orderingGroup != null)
            {
                orderingGroup.QuantityPicking = 0;
                orderingGroup.QuantityReserve = 0;
                orderingGroup.QuantityRebut = 0;
                orderingGroup.QuantityTransfert = 0;
                await repository.UpdateAsync(orderingGroup, saveChanges: false, cancellationToken: token);
            }
        }
    }
}