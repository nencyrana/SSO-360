using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CancelSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CloseSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.CreatedSupplierOrder;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderDetail;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.SupplierOrderState;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.UpdateSupplierOrder;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using static Crosslog.Crossdesk360.Domain.RequestModels.SupplierOrderRequests;
using static Crosslog.Crossdesk360.Domain.Results.ReceptionResults;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class SupplierOrderService(IGlobalCustomerRepository repository,
                                      IUserContext userContext,
                                      IGlobalCustomerService globalCustomerService,
                                      IMessageService messageService,
                                      ICustomExceptionService customExceptionService,
                                      IToolsService toolsService) : ISupplierOrderService
    {
        public async Task<List<GetSupplierOrdersResult>> GetSupplerOrdersAsync(GetSupplierOrdersQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            var sqlWithParams = GetSupplierOrderSqlQueryBuilder.BuildQuery(query, customerId);
            List<SupplierOrderesEFQueryResult> sqlResult = await repository.GetSqlQuery<SupplierOrderesEFQueryResult>(
                                sqlWithParams.Sql,
                                sqlWithParams.Parameters).ToListAsync(token);

            List<GetSupplierOrdersResult> result = sqlResult.Select(a => new GetSupplierOrdersResult
            {
                DeliveryOrderState = a.DeliveryOrderState,
                OrderNumber = a.OrderNumber,
                State = a.State,
                SupplierName = a.SupplierName,
                ArrivalDate = a.ArrivalDate,
                OrderedDate = a.OrderedDate,
                DeliveryDate = a.DeliveryDate,
                InitialQuantity = a.InitialQuantity,
                CurrentQuantity = a.CurrentQuantity,
                ToleratedRetailCount = a.ToleratedRetailCount,
                TotalOrderedQuantity = a.TotalOrderedQuantity,
                TotalQuantity = a.TotalQuantity,
                StateLabel = a.StateLabel,
                ReceptionTolerance = a.ReceptionTolerance
            }).ToList();

            return result;
        }
        public async Task<GetSupplierOrdersResult> GetSupplierOrderDetailAsync(SupplierOrderDetailQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string sqlQuery = SupplierOrderQueries.SQL_SUPPLIER_ORDER_DETAIL;
            SupplierOrderDetailEFQueryResult? supplierOrder = await repository.GetSqlQuery<SupplierOrderDetailEFQueryResult>(sqlQuery,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("OrderNumber", query.OrderNumber)
                ).FirstOrDefaultAsync(token);

            if (supplierOrder == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNotFound, token);
            }
            GetSupplierOrdersResult result = new GetSupplierOrdersResult
            {
                SupplierOrderId = supplierOrder.SupplierOrderId,
                OrderNumber = supplierOrder.OrderNumber,
                SupplierName = supplierOrder.SupplierName,
                Comment = supplierOrder.Comment,
                StateLabel = supplierOrder.Label,
                CustomsDeclarationId = supplierOrder.CustomsDeclarationId,
                State = supplierOrder.State,
                CurrentQuantity = supplierOrder.CurrentQuantity,
                InitialQuantity = supplierOrder.InitialQuantity,
                ArrivalDate = supplierOrder.ArrivalDate,
                OrderedDate = supplierOrder.OrderedDate,
                CreatedDate = supplierOrder.CreatedDate,
                DeliveryOrderNumber = supplierOrder.DeliveryOrderNumber,
                ExternalOrderNumber = supplierOrder.ExternalOrderNumber,
                DeliveryOrderState = supplierOrder.DeliveryOrderState,
                DeliveryDate = supplierOrder.DeliveryDate,
                TotalOrderedQuantity = supplierOrder.TotalOrderedQuantity,
                DeliveryOrderText = supplierOrder.DeliveryOrderNumber ?? "Non renseigné"
            };
            if (supplierOrder.CustomsDeclarationId != 0)
            {
                result.CustomsDeclarationNumber = await GetCustomsDeclarationNumberAsync(supplierOrder.CustomsDeclarationId, token);
            }
            result.ImaNumberEnable = await globalCustomerService.GetParameterValueAsync(customerId, "gestion_ima", token) != "0";
            return result;
        }
        public async Task<List<GetSupplierOrderLinesResult>> GetSupplierOrderLinesAsync(GetSupplierOrderLinesQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string sqlQuery = SupplierOrderQueries.SQL_SUPPLIER_ORDER_LINES_GET;
            var result = await repository.GetSqlQuery<SupplierOrderLinesEFQueryResult>(sqlQuery,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("OrderNumber", query.OrderNumber)
                ).Select(a => new GetSupplierOrderLinesResult
                {
                    Code = a.ProductCode,
                    ExternalCode = a.ExternalCode,
                    TaxCode = a.TvaCode,
                    UnitPrice = a.UnitPriceIncludingTva,
                    BarCode = a.BarCode,
                    Supplier = a.Supplier,
                    Label = a.ProductName,
                    InitialQuantity = a.InitialQuantity,
                    CurrentQuantity = a.CurrentQuantity,
                    OrderedQuantity = a.TotalQuantityMovement,
                }).ToListAsync(token);

            return result;
        }
        public async Task<List<GetSupplierOrderMovementsResult>> GetSupplierOrderMovementsAsync(GetSupplierOrderMovementsQuery query, CancellationToken token)
        => await repository.GetSqlQuery<GetSupplierOrderMovementsResult>(SupplierOrderQueries.SQL_SUPPLIER_ORDER_MOVEMENTS_GET,
                    new MySqlParameter("CustomerId", userContext.CustomerId),
                    new MySqlParameter("OrderNumber", query.OrderNumber)
                ).ToListAsync(token);

        public async Task<List<GetSupplierOrderStorageResult>> GetSupplierOrderStorageAsync(GetSupplierOrderStorageQuery query, CancellationToken token)
        => await repository.GetSqlQuery<GetSupplierOrderStorageResult>(SupplierOrderQueries.SQL_SUPPLIER_ORDER_STORAGE_GET,
                    new MySqlParameter("CustomerId", userContext.CustomerId),
                    new MySqlParameter("OrderNumber", query.OrderNumber)
                ).ToListAsync(token);

        public async Task<bool> CloseSupplierOrderAsync(CloseSupplierOrderQuery command, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(token);
            int affectedRows = await repository
                .GetQuery<SupplierOrder>()
                .Where(x => x.OrderNumber == command.OrderNumber && x.CustomerId == customerId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(so => so.State, command.State), token);

            if (affectedRows == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{name}", "Supplier Order" }
                            };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotFound, errorParams, token);
            }

            SupplierOrderEvent supplierOrderEvent = new SupplierOrderEvent
            {
                State = command.State,
                CustomerId = customerId,
                OrderNumber = command.OrderNumber,
                CreatedDate = DateTime.Now,
                Code = command.IsClose ? "40" : "20",
                CreatedLogin = userName,
                Comment = command.IsClose ? "Solde de la commande fournisseur" : "Réouverture de la commande fournisseur"
            };

            await repository.AddAsync<SupplierOrderEvent>(supplierOrderEvent, cancellationToken: token);
            return true;
        }
        public async Task<bool> CancelSupplierOrderAsync(CancelSupplierOrderQuery query, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            int affectedRows = await repository
                .GetQuery<SupplierOrder>()
                .Where(x => x.OrderNumber == query.OrderNumber && x.CustomerId == customerId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(so => so.State, "99"), token);

            if (affectedRows == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                            {
                                { "{name}", "Supplier Order" }
                            };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotFound, errorParams, token);
            }

            return true;
        }
        public async Task<Result> CreateSupplierOrderAsync(CreateSupplierOrderCommand command, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string userName = await globalCustomerService.GetCurrentUserLoginAsync(token);
            bool isExistSupplierOrder = await repository.GetQuery<SupplierOrder>().
                                            AnyAsync(x => x.OrderNumber == command.OrderNumber && x.CustomerId == customerId, token);
            if (isExistSupplierOrder)
            {
                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderALreadyExsists, token));
            }
            await ValidateIdentifiant(command.OrderNumber);

            command.OrderNumberMother = command.OrderNumber;

            return await repository.ExecuteInTransactionAsync<Result>(async () =>
            {
                if (!string.IsNullOrEmpty(command.CustomsDeclarationNumber))
                {
                    command.CustomsDeclarationId = await GetCustomsDeclarationIdAsync(customerId, command.CustomsDeclarationNumber, userName, token);
                }
                int supplieOrderId = await CreateSupplierOrderAsync(customerId, command, token);

                await CreateOrderRetailsSupplierOrderAsync(command, customerId, supplieOrderId, userName, token);
                await CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = customerId,
                    OrderNumber = command.OrderNumber,
                    EventCode = "10",
                    Login = userName,
                    Comment = string.Empty,
                    OrderState = "10"
                }, token);

                return Result.Success();
            }, token);
        }
        public async Task<bool> UpdateSupplierOrderAsync(UpdateSupplierOrderCommand command, CancellationToken token)
        {
            int customerId = userContext.CustomerId;
            string userName = userContext.UserName;
            SupplierOrder? supplierOrder = await repository.GetQuery<SupplierOrder>().
                                            FirstOrDefaultAsync(x => x.OrderNumber == command.OrderNumber && x.CustomerId == customerId, token);
            if (supplierOrder == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SupplierOrderNotExist, token);
            }
            if (supplierOrder.State != "10")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ModifyingSupplierOrderIsNotAllowed, token);
            }
            command.CustomsDeclarationId = 0;
            return await repository.ExecuteInTransactionAsync<bool>(async () =>
            {
                if (!string.IsNullOrEmpty(command.CustomsDeclarationNumber))
                {
                    command.CustomsDeclarationId = await GetCustomsDeclarationIdAsync(customerId, command.CustomsDeclarationNumber, userName, token);
                }
                await UpdateSupplierOrderAsync(supplierOrder, command, token);
                await DeleteProductSerialNumbersAsync(command.SupplierOrderId, token);
                await DeleteSupplierOrderRetailAsync(customerId, command.OrderNumber, token);
                await CreateOrderRetailsSupplierOrderAsync(command, customerId, command.SupplierOrderId, userName, token);
                await CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = customerId,
                    OrderNumber = command.OrderNumber,
                    EventCode = "20",
                    Login = userName,
                    Comment = string.Empty,
                    OrderState = "10"
                }, token);
                return true;
            }, token);
        }
        public async Task<List<SupplierOrderStateResult>> GetSupplierOrderStateAsync(CancellationToken token)
        {
            var supplierOrderState = await repository.GetQuery<SupplierOrderState>()
                                     .OrderBy(x => x.Rank).ToListAsync(token);

            if (supplierOrderState.Count > 0)
            {
                return supplierOrderState.Adapt<List<SupplierOrderStateResult>>();
            }
            return [];
        }
        private async Task<int> CreateSupplierOrderAsync(int customerId, SupplierOrderResult command, CancellationToken token, bool saveChanges = true)
        {
            SupplierOrder supplierOrder = new SupplierOrder
            {
                CustomerId = customerId,
                OrderNumber = command.OrderNumber,
                OrderNumberMother = command.OrderNumberMother,
                SupplierName = command.SupplierName,
                Comment = command.Comment,
                DeliveryDate = command.DeliveryDate,
                State = "10",
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
                ExternalOrderNumber = command.ExternalOrderNumber,
                CustomsDeclarationId = command.CustomsDeclarationId != 0 ? command.CustomsDeclarationId : (int?)null
            };
            await repository.AddAsync<SupplierOrder>(supplierOrder, saveChanges, cancellationToken: token);
            return supplierOrder.SupplierOrderId;
        }
        private async Task CreateOrderRetailsSupplierOrderAsync(SupplierOrderResult command, int customerId, int supplierOrderId, string userName, CancellationToken token)
        {
            bool lotRequired = await globalCustomerService.GetParameterValueAsync(customerId, "supplierorder_lot_required", token) == "1";
            bool manageSNonSupplierOrder = await globalCustomerService.GetParameterValueAsync(customerId, "ManageSNonSupplierOrder", token) == "1";

            if (command.Lines == null || command.Lines.Count == 0)
                return;

            var lineCodes = command.Lines.Select(l => l.Code.Trim()).Distinct().ToList();
            var lotPairs = command.Lines
                                    .Where(l => !string.IsNullOrEmpty(l.LotCode))
                                    .Select(l => new { Code = l.Code.Trim(), l.LotCode })
                                    .Distinct()
                                    .ToList();

            var products = await repository.GetQuery<Product>()
                                    .Where(p => p.CustomerId == customerId && lineCodes.Contains(p.ProductCode!))
                                    .Select(p => new { p.ProductId, p.ProductCode, p.Family, p.SerialNumber, p.LotManaged })
                                    .ToListAsync(token);

            var productLots = await repository.GetQuery<ProductLot>()
                                    .Where(pl => pl.CustomerId == customerId &&
                                    lineCodes.Contains(pl.ProductCode!) &&
                                    lotPairs.Select(x => x.LotCode).Contains(pl.ProductLotCode))
                                    .ToListAsync(token);

            var stockstates = await repository.GetAllAsync<StockState>(token);

            var duplicateGroups = command.Lines
                                    .GroupBy(x => new { Code = x.Code.Trim(), x.LotCode })
                                    .Where(g => g.Count() > 1)
                                    .ToList();

            if (duplicateGroups.Count > 0)
            {
                var dup = duplicateGroups.FirstOrDefault();
                Dictionary<string, string> errorParams = new()
                {
                    { "{0}", dup.Key.Code },
                    { "{1}", command.OrderNumber }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.DuplicateProductCommad, errorParams, token);
            }

            var newProductLots = new List<ProductLot>();
            var newSupplierOrderRetails = new List<SupplierOrderRetail>();
            var productSerialNumbers = new List<SupplierOrderResult.productSerialNumberResult>();

            foreach (var line in command.Lines)
            {
                var product = products.FirstOrDefault(p => p.ProductCode == line.Code.Trim());

                if (product == null)
                {
                    Dictionary<string, string> errorParams = new()
                        {
                            { "{code}", line.Code },
                            { "{orderNumber}", command.OrderNumber }
                        };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFoundForThisCode, errorParams, token);
                }

                if (lotRequired && product.LotManaged == 1 && string.IsNullOrEmpty(line.LotCode))
                {
                    Dictionary<string, string> errorParams = new()
                    {
                        { "{lotCode}", line.Code },
                        { "{orderNumber}", command.OrderNumber }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LotNotFoundForThisOrder, errorParams, token);
                }

                if (!string.IsNullOrEmpty(command.CustomsDeclarationNumber) && string.IsNullOrEmpty(product.Family))
                {
                    Dictionary<string, string> errorParams = new()
                    {
                        { "{code}", line.Code },
                        { "{orderNumber}", command.OrderNumber }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductFamilyRequiredForCustomsDeclaration, errorParams, token);
                }
                if (!string.IsNullOrEmpty(line.LotCode))
                {
                    var productLot = productLots.FirstOrDefault(pl =>
                        pl.ProductCode == line.Code.Trim() && pl.ProductLotCode == line.LotCode);

                    if (productLot == null)
                    {
                        if (!line.ExpiredDate.HasValue)
                        {
                            Dictionary<string, string> errorParams = new()
                            {
                                { "{lotCode}", line.LotCode },
                                { "{code}", line.Code },
                                { "{orderNumber}", command.OrderNumber }
                            };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ExpireDateRequiredForProductInOrder, errorParams, token);
                        }
                        newProductLots.Add(new ProductLot
                        {
                            CustomerId = customerId,
                            ProductCode = line.Code.Trim(),
                            ProductLotCode = line.LotCode,
                            ExpiredDate = line.ExpiredDate.Value,
                            ReceiptQuantity = 0,
                            ReceiptReserveQuantity = 0,
                            ReceiptRebutQuantity = 0
                        });
                    }
                }
                await CreateSupplierOrderRetailAsync(customerId, command.OrderNumber, line, token);

                if (manageSNonSupplierOrder && product.SerialNumber == 1)
                {
                    if (line.ProductSerialNumbers == null || line.ProductSerialNumbers.Count != line.InitialQuantity)
                    {
                        Dictionary<string, string> errorParams = new()
                        {
                            { "{lotCode}", line.LotCode! },
                            { "{code}", line.Code },
                            { "{orderNumber}", command.OrderNumber }
                        };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ExpireDateRequiredForProductInOrder, errorParams, token);
                    }

                    if (line.ProductSerialNumbers != null)
                    {
                        foreach (var sn in line.ProductSerialNumbers)
                        {
                            if (string.IsNullOrEmpty(sn.SerialNumber))
                            {
                                Dictionary<string, string> errorParams = new()
                                {
                                    { "{code}", line.Code }
                                };
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ExpireDateRequiredForProductInOrder, errorParams, token);
                            }

                            int stockStateId = stockstates
                                .FirstOrDefault(x => x.StateCode == (sn.StockState?.ToUpper(CultureInfo.InvariantCulture).Trim() ?? "A1"))
                                ?.StockStateId ?? 0;
                            if (stockStateId == 0)
                            {
                                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidStockState, token);
                            }

                            productSerialNumbers.Add(new SupplierOrderResult.productSerialNumberResult
                            {
                                ProductId = product.ProductId,
                                SerialNumber = sn.SerialNumber.Trim(),
                                SupplierOrderId = supplierOrderId,
                                StockStateId = stockStateId,
                                SerialNumberInternalStateId = 1,
                                CreatedDate = DateTime.Now,
                                CreatedLogin = userName,
                                LastModifDate = DateTime.Now,
                                LastModifLogin = userName
                            });
                        }
                    }
                }
                else if ((!manageSNonSupplierOrder || product.SerialNumber == 0) && line.ProductSerialNumbers?.Any() == true)
                {
                    Dictionary<string, string> errorParams = new()
                    {
                        { "{code}", line.Code }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SerialNumbrDisableOrInPurchaseOrder, errorParams, token);
                }
            }
            if (newProductLots.Count > 0)
                await repository.AddRangeAsync(newProductLots, cancellationToken: token);

            if (newSupplierOrderRetails.Count > 0)
                await repository.AddRangeAsync(newSupplierOrderRetails, cancellationToken: token);

            if (productSerialNumbers.Count > 0)
                await repository.AddRangeAsync(productSerialNumbers, cancellationToken: token);
        }
        private async Task CreateSupplierOrderRetailAsync(int customerId, string orderNumber, SupplierOrderResult.LineResults supplierOrderRetailResult, CancellationToken token, bool saveChanges = true)
        {
            SupplierOrderRetail supplierOrderRetail = new SupplierOrderRetail
            {
                CustomerId = customerId,
                OrderNumber = orderNumber,
                ProductCode = supplierOrderRetailResult.Code.Trim(),
                ProductLotCode = supplierOrderRetailResult.LotCode,
                ExpiredDate = supplierOrderRetailResult.ExpiredDate,
                InitialQuantity = supplierOrderRetailResult.InitialQuantity,
                UpdatedDate = DateTime.Now,
                DockingQuantity = 0
            };
            await repository.AddAsync<SupplierOrderRetail>(supplierOrderRetail, saveChanges, cancellationToken: token);
        }
        private async Task<int> GetCustomsDeclarationIdAsync(int customerId, string customsDeclarationNumber, string userName, CancellationToken token)
        {
            int? customsDeclarationId = await repository.GetQuery<CustomsDeclaration>()
                .Where(x => x.Number == customsDeclarationNumber && x.CustomerId == customerId)
                .Select(a => a.CustomsDeclarationId)
                .FirstOrDefaultAsync(token);

            if (customsDeclarationId.HasValue)
            {
                return customsDeclarationId.Value;
            }
            else
            {
                CustomsDeclaration customsDeclaration = new CustomsDeclaration
                {
                    CustomerId = customerId,
                    CreatedDate = DateTime.UtcNow,
                    Login = userName,
                    Number = customsDeclarationNumber,
                };
                await repository.AddAsync<CustomsDeclaration>(customsDeclaration, cancellationToken: token);
                return customsDeclaration.CustomsDeclarationId;
            }
        }
        public async Task CreateSupplierOrderEventAsync(SupplierOrderEventRequest request, CancellationToken token, bool saveChanges = true)
        {
            SupplierOrderEvent supplierOrderEvent = new SupplierOrderEvent
            {
                CustomerId = request.CustomerId,
                OrderNumber = request.OrderNumber,
                Code = request.EventCode,
                CreatedDate = DateTime.Now,
                CreatedLogin = request.Login,
                Comment = request.Comment,
                State = request.OrderState
            };
            await repository.AddAsync(supplierOrderEvent, saveChanges, cancellationToken: token);
        }
        private async Task UpdateSupplierOrderAsync(SupplierOrder supplierOrder, UpdateSupplierOrderCommand command, CancellationToken token)
        {
            supplierOrder.SupplierName = command.SupplierName;
            supplierOrder.Comment = command.Comment;
            supplierOrder.ExternalOrderNumber = command.ExternalOrderNumber;
            supplierOrder.CustomsDeclarationId = command.CustomsDeclarationId == 0 ? null : command.CustomsDeclarationId;
            supplierOrder.DeliveryDate = command.DeliveryDate;
            await repository.UpdateAsync<SupplierOrder>(supplierOrder, cancellationToken: token);
        }
        private async Task DeleteProductSerialNumbersAsync(int supplierOrderId, CancellationToken token)
        => await repository.DeleteAsync<ProductSerialNumber>(supplierOrderId, cancellationToken: token);

        private async Task DeleteSupplierOrderRetailAsync(int customerid, string orderNumber, CancellationToken token)
         => await repository.GetQuery<SupplierOrderRetail>()
               .Where(x => x.CustomerId == customerid && x.OrderNumber == orderNumber)
               .ExecuteDeleteAsync(token);

        private async Task<string?> GetCustomsDeclarationNumberAsync(int? customsDeclarationId, CancellationToken token)
         => await repository.GetQuery<CustomsDeclaration>()
                                       .Where(x => x.CustomsDeclarationId == customsDeclarationId)
                                       .Select(a => a.Number).FirstOrDefaultAsync(token) ?? string.Empty;
        private async Task ValidateIdentifiant(string orderNumber)
        {
            if (!Regex.IsMatch(orderNumber, "^[A-Za-z0-9 \\\\/_-]+$", RegexOptions.IgnoreCase) || orderNumber.Trim() != orderNumber)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SpecialCharacterProhibitted);
            }
        }

        public async Task<DateTime?> GetSupplierOrderArrivalDateAsync(int customerId, string supplierOrderNumber, CancellationToken cancellationToken)
        => await repository.GetQuery<SupplierOrder>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == supplierOrderNumber)
                .Select(x => x.ArrivalDate)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task UpdateSupplierOrderArrivalDateAsync(int customerId, string supplierOrderNumber, DateTime supplierArrivalRetailDate, CancellationToken cancellationToken)
         => await repository.GetQuery<SupplierOrder>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == supplierOrderNumber)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(x => x.ArrivalDate, supplierArrivalRetailDate),
                    cancellationToken);

        public async Task<List<LigneCommandeFournisseurEntity>> GetSupplierOrderRetailAsync(int customerId, string supplierOrderNumber, CancellationToken cancellationToken)
         => await (
               from sor in repository.GetQuery<SupplierOrderRetail>()
               join p in repository.GetQuery<Product>()
                   on new { sor.ProductCode, sor.CustomerId }
                   equals new { p.ProductCode, p.CustomerId }
               where sor.CustomerId == customerId && sor.OrderNumber == supplierOrderNumber
               select new LigneCommandeFournisseurEntity
               {
                   ProductCode = sor.ProductCode ?? string.Empty,
                   ProductBarCode = p.BarCode ?? string.Empty,
                   ProductExternalCode = p.ExternalCode,
                   ProductBarInternalCode = p.BarCodeInternal ?? string.Empty,
                   Quantity = sor.InitialQuantity - sor.CurrentQuantity
               }
           ).ToListAsync(cancellationToken);

        public async Task ValidateSupplierOrderRetailQuantityAsync(int customerId, string supplierOrderNumber, string productCode, int quantity, CancellationToken cancellationToken)
         => await repository
               .GetQuery<SupplierOrderRetail>()
               .Where(x => x.CustomerId == customerId
                        && x.OrderNumber == supplierOrderNumber
                        && x.ProductCode == productCode)
               .ExecuteUpdateAsync(
                   updates => updates
                       .SetProperty(
                           x => x.CurrentQuantity,
                           x => x.InitialQuantity - quantity),
                   cancellationToken);

        public async Task UpdateCommandeFournisseurStateAsync(int customerId, string supplierOrderNumber, string state, CancellationToken cancellationToken, bool saveChanges = true)
        {
            var supplierOrder = await repository
               .GetQuery<SupplierOrder>()
               .Where(o => o.CustomerId == customerId && o.OrderNumber == supplierOrderNumber)
               .FirstOrDefaultAsync();

            if (supplierOrder == null) return;

            supplierOrder.State = state;
            supplierOrder.UpdatedDate = DateTime.Now;
            await repository.UpdateAsync(supplierOrder, saveChanges, cancellationToken);
        }

        public async Task UpdateCommandeFournisseurOrderingGroupNumberAsync(int customerId, string supplierOrderNumber, int orderingGroupNumber, CancellationToken cancellationToken)
         => await repository
               .GetQuery<SupplierOrder>()
               .Where(o => o.CustomerId == customerId && o.OrderNumber == supplierOrderNumber)
               .ExecuteUpdateAsync(
                   updates => updates
                       .SetProperty(o => o.OrderingGroupNumber, orderingGroupNumber),
                   cancellationToken);

        public async Task<List<CommandeFournisseurResult>> GetSupplierOrdersListAsync(int customerId, GetCommandeFournisseurListCommand commandeFournisseurRechercheResult, CancellationToken cancellationToken)
        {
            List<CommandeFournisseurResult> commandeFournisseurResult = await GetSupplierOrdersAsync(customerId, commandeFournisseurRechercheResult, cancellationToken);

            string blockDynamicCommandeFournisseur = await globalCustomerService.GetParameterValueAsync(customerId, "block_dynamic_cf", cancellationToken);

            if (blockDynamicCommandeFournisseur == "0" &&
            (commandeFournisseurResult == null || commandeFournisseurResult.Count == 0) &&
            commandeFournisseurRechercheResult!.ProductsCodes != null &&
            commandeFournisseurRechercheResult.ProductsCodes.Count == 1 &&
            string.IsNullOrEmpty(commandeFournisseurRechercheResult.Number) &&
            string.IsNullOrEmpty(commandeFournisseurRechercheResult.ProductLabel) &&
            string.IsNullOrEmpty(commandeFournisseurRechercheResult.SupplierName))
            {
                string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, commandeFournisseurRechercheResult.ProductsCodes[0], cancellationToken);
                if (string.IsNullOrEmpty(productCodeInternal))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductAnomaly, cancellationToken);
                }

                GetCommandeFournisseurListCommand commandeFournisseurRechercheDynamicResult = new GetCommandeFournisseurListCommand();
                commandeFournisseurRechercheDynamicResult.Number = "DCF_" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                commandeFournisseurResult = await GetSupplierOrdersAsync(customerId, commandeFournisseurRechercheDynamicResult, cancellationToken);

                if (commandeFournisseurResult == null || commandeFournisseurResult.Count == 0)
                {
                    SupplierOrderResult supplierOrderEntity = new SupplierOrderResult();
                    supplierOrderEntity.OrderNumber = commandeFournisseurRechercheDynamicResult.Number;
                    supplierOrderEntity.OrderNumberMother = commandeFournisseurRechercheDynamicResult.Number;
                    supplierOrderEntity.SupplierName = "Unknown";

                    await CreateSupplierOrderAsync(customerId, supplierOrderEntity, cancellationToken, false);
                    await UpdateCommandeFournisseurStateAsync(customerId, supplierOrderEntity.OrderNumber, "30", cancellationToken, false);
                    await CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                    {
                        CustomerId = customerId,
                        OrderNumber = supplierOrderEntity.OrderNumber,
                        EventCode = "10",
                        Login = "DCF",
                        Comment = string.Empty,
                        OrderState = "30"
                    }, cancellationToken, false);

                    commandeFournisseurResult = await GetSupplierOrdersAsync(customerId, commandeFournisseurRechercheDynamicResult, cancellationToken);
                }
                if (!await ExistDynamicCommandeFournisseurLineAsync(customerId, commandeFournisseurRechercheDynamicResult.Number, productCodeInternal, cancellationToken))
                {
                    await CreateSupplierOrderRetailAsync(customerId, commandeFournisseurRechercheDynamicResult.Number, new SupplierOrderResult.LineResults() { Code = productCodeInternal }, cancellationToken, false);
                }
            }

            await repository.SaveChangesAsync(cancellationToken);
            return commandeFournisseurResult!;
        }

        public async Task<List<CommandeFournisseurResult>> GetSupplierOrdersAsync(int customerId, GetCommandeFournisseurListCommand search, CancellationToken cancellationToken = default)
        {
            SqlBuilder sqlBuilder = SqlBuilder.FromRaw("SupplierOrder")
                .SelectRaw("SupplierOrder.OrderNumber Number")
                .SelectRaw("SupplierOrder.SupplierName")
                .SelectRaw("SupplierOrder.State")
                .SelectRaw("SupplierOrder.CreatedDate")
                .SelectRaw("SupplierOrder.UpdatedDate")
                .WhereRaw("SupplierOrder.CustomerId = @CustomerId")
                .OrderBy("SupplierOrder.UpdatedDate DESC");

            sqlBuilder.AddParameter("@CustomerId", customerId);

            string defaultNumber = "DCF_" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

            // Case: only allow state 10 or 20 if not today's DCF number
            if (search.Number != defaultNumber)
            {
                sqlBuilder.WhereRaw("(SupplierOrder.State = 10 OR SupplierOrder.State = 20)");
            }

            if (!string.IsNullOrEmpty(search.Number))
            {
                sqlBuilder.WhereRaw("SupplierOrder.OrderNumber = @OrderNumber");
                sqlBuilder.AddParameter("@OrderNumber", search.Number);
            }
            else
            {
                if (!string.IsNullOrEmpty(search.SupplierName))
                {
                    sqlBuilder.WhereRaw("SupplierOrder.SupplierName LIKE @SupplierName");
                    sqlBuilder.AddParameter("@SupplierName", $"%{search.SupplierName}%");
                }

                if (!string.IsNullOrEmpty(search.ProductLabel) || (search.ProductsCodes?.Count > 0))
                {
                    // Build subquery with SqlBuilder
                    var subQuery = SqlBuilder.FromRaw("SupplierOrderRetail")
                        .JoinRaw("INNER JOIN Product ON Product.ProductCode = SupplierOrderRetail.ProductCode " +
                                 "AND Product.CustomerId = @CustomerId")
                        .SelectRaw("SupplierOrderRetail.OrderNumber")
                        .WhereRaw("SupplierOrderRetail.CustomerId = @CustomerId")
                        .WhereRaw("(SupplierOrderRetail.InitialQuantity - SupplierOrderRetail.CurrentQuantity) > 0");

                    subQuery.AddParameter("@CustomerId", customerId);

                    if (search.ProductsCodes?.Count > 0)
                    {
                        var conditions = new List<string>();
                        for (int i = 0; i < search.ProductsCodes.Count; i++)
                        {
                            string paramName = $"@ProductCode{i}";
                            subQuery.AddParameter(paramName, search.ProductsCodes[i]);

                            conditions.Add(
                                $"(Product.ProductCode = {paramName} OR " +
                                $"Product.BarCode = {paramName} OR " +
                                $"Product.ExternalCode = {paramName} OR " +
                                $"Product.BarCodeInternal = {paramName})"
                            );
                        }

                        subQuery.WhereRaw("(" + string.Join(" OR ", conditions) + ")");
                        subQuery.GroupBy("SupplierOrderRetail.OrderNumber");
                        subQuery.HavingRaw($"COUNT(SupplierOrderRetail.OrderNumber) = {search.ProductsCodes.Count}");
                    }
                    else
                    {
                        subQuery.WhereRaw("(Product.ProductName LIKE @ProductLabel " +
                                          "OR Product.ProductCode LIKE @ProductLabel " +
                                          "OR Product.ProductCodeInformation LIKE @ProductLabel " +
                                          "OR Product.Description LIKE @ProductLabel " +
                                          "OR Product.BarCode LIKE @ProductLabel " +
                                          "OR Product.ExternalCode LIKE @ProductLabel)");
                        subQuery.AddParameter("@ProductLabel", $"%{search.ProductLabel}%");
                        subQuery.GroupBy("SupplierOrderRetail.OrderNumber");
                    }

                    sqlBuilder.WhereRaw($"SupplierOrder.OrderNumber IN ({subQuery.ToSql()})");

                    // merge subquery params into main query
                    foreach (var kvp in subQuery.GetParameters())
                    {
                        sqlBuilder.AddParameter(kvp.Key, kvp.Value);
                    }
                }
            }

            // Execute query using repository
            var supplierOrders = await repository
                .GetSqlQuery<CommandeFournisseurResult>(
                    sqlBuilder.ToSql(),
                    sqlBuilder.GetMySqlParams())
                .ToListAsync(cancellationToken);

            return supplierOrders;
        }

        public async Task<bool> ExistDynamicCommandeFournisseurLineAsync(int customerId, string supplierOrderNumber, string productCodeInternal, CancellationToken cancellationToken = default)
        => await repository.GetQuery<SupplierOrderRetail>()
                .AnyAsync(x =>
                    x.CustomerId == customerId &&
                    x.OrderNumber == supplierOrderNumber &&
                    x.ProductCode == productCodeInternal,
                    cancellationToken);

        public async Task<List<LigneCommandeFournisseurEntity>> GetSupplierOrdersRetailsAsync(int customerId, string productCode, string productLabel, string supplierOrderNumber, CancellationToken cancellationToken)
        {
            SqlBuilder sqlBuilder = SqlBuilder
                .FromRaw("SupplierOrderRetail")
                .SelectRaw("ResupplyThreshold, PickingSector, SupplierOrderRetailId, ProductAssortmentId, DefaultLocationType, " +
                           "CategoryTypeCode, ProductBillingTypeId, Description, ProductLotId, PickingQuantity, OrderNumber, " +
                           "SupplierOrderRetail.ProductCode, SupplierOrderRetail.ProductLotCode, ExpiredDate, InitialQuantity, " +
                           "CurrentQuantity, DockingQuantity, ProductName, PictureUrl, Sector, Location.Code, Reserve, Full, " +
                           "Location.Quantity, Weight, CalculatedWeight, BarCode, ExternalCode, ProductCodeInformation, " +
                           "BarCodeInternal, LotManaged, ReceiptQuantity, ReceiptReserveQuantity, Location.Type, StockRatio")
                .JoinRaw($"INNER JOIN Product ON Product.CustomerId=?CustomerId AND Product.ProductCode=SupplierOrderRetail.ProductCode")
                .JoinRaw($"LEFT JOIN Location ON Location.CustomerId=?CustomerId AND Location.ProductCode=Product.ProductCode")
                .WhereRaw("OrderNumber = ?OrderNumber")
                .OrderBy("Product.ProductName");

            if (!string.IsNullOrEmpty(productCode))
            {
                sqlBuilder.WhereRaw("SupplierOrderRetail.ProductCode = ?ProductCode");
                sqlBuilder.AddParameter("ProductCode", productCode);
            }
            else if (!string.IsNullOrEmpty(productLabel))
            {
                sqlBuilder.WhereRaw("ProductName LIKE ?ProductLabel");
                sqlBuilder.AddParameter("ProductLabel", $"%{productLabel}%");
            }

            sqlBuilder.AddParameter("CustomerId", customerId);
            sqlBuilder.AddParameter("OrderNumber", supplierOrderNumber);

            List<LigneCommandeFournisseurEntity> rows = await repository
                .GetSqlQuery<LigneCommandeFournisseurEntity>(sqlBuilder.ToSql(), sqlBuilder.GetMySqlParams())
                .ToListAsync(cancellationToken);

            return rows;
        }

        public async Task<bool> SupplierOrderIsInitializedAsync(
            int customerId,
            string supplierOrderNumber,
            CancellationToken cancellationToken = default)
        {
            bool exists = await repository.GetQuery<SupplierOrder>()
                .AnyAsync(so =>
                    so.CustomerId == customerId &&
                    so.OrderNumber == supplierOrderNumber &&
                    so.State == "10",
                    cancellationToken);

            return !exists;
        }

    }
}
