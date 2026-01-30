using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CrossDockingService(
        IGlobalCustomerRepository repository, IUserContext userContext, IToolsService toolsService,IReturnService returnService,IQuickAccessService quickAccessService,IPrinterService printService,ICustomExceptionService customExceptionService,IParcelingService parcelingService,IGlobalCustomerService globalCustomerService) : ICrossDockingService
    {

        public async Task UpdateQuantityMovementAsync(int customerId,int quantityMovement, CancellationToken cancellationToken)
        {
            await repository
                .GetQuery<Customer>()
                .Where(c => c.CustomerId == customerId)
                .ExecuteUpdateAsync(x=>x.SetProperty(s=> s.QuantityMovement,quantityMovement),cancellationToken);
        }
      
        public async Task<bool> BurstDockingHaveSupplyOrderAsync(int customerId,string supplyOrderNumber, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<BurstDocking>()
                .AnyAsync(x => x.CustomerId == customerId
                               && x.SupplyOrderNumber == supplyOrderNumber,
                          cancellationToken);
        }
        public async Task<List<GetOrdersResult>> GetOrdersByStateAsync(int customerId,string stateCode, string lockCode, CancellationToken cancellationToken)
        {
            var orders = await repository
                .GetQuery<Order>()
                .Where(o => o.CustomerId == customerId
                         && o.StateCode == stateCode
                         && o.LockCode == lockCode)
                .OrderBy(o => o.Priority)
                .ThenBy(o => o.RunLogisticDate ?? o.OrderDate)
                .ThenByDescending(o => o.RunLogisticPriority)
                .ThenBy(o => o.OrderNumber)
                .Select(o => new GetOrdersResult
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    RunLogisticDate = o.RunLogisticDate,
                    AppointmentDate = o.AppointmentDate,
                    PlanningBlocked = o.PlanningBlocked
                })
                .ToListAsync(cancellationToken);

            return orders;
        }
        public async Task<List<OrderLineResponse>> GetOrderLinesAsync(int customerId,string orderNumber, CancellationToken cancellationToken)
        {

            var lines = await repository
                .GetSqlQuery<OrderLineResponse>(
                    CrossDockingQueries.SQL_ORDER_LINES_GET,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("OrderNumber", orderNumber))
                .ToListAsync(cancellationToken);
                        return lines;
        }

        public async Task<bool> SupplyOrderContentProductAsync(int customerId,string supplyOrderNumber, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            var availableQuantity = await repository.GetQuery<SupplierOrderRetail>()
                .Where(s => s.CustomerId == customerId
                            && s.OrderNumber == supplyOrderNumber
                            && s.ProductCode == productCode)
                .Select(s => s.InitialQuantity - s.CurrentQuantity - s.DockingQuantity)
                .FirstOrDefaultAsync(cancellationToken);

            return availableQuantity >= quantity;
        }
        public async Task UpdateSupplyOrderProductCrossdockingAsync(int customerId,string supplyOrderNumber, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
             await repository
                .GetQuery<SupplierOrderRetail>()
                .Where(x =>
                    x.CustomerId == customerId &&
                    x.OrderNumber == supplyOrderNumber &&
                    x.ProductCode == productCode)
                .ExecuteUpdateAsync(x => x.SetProperty(s => s.DockingQuantity, s => s.DockingQuantity + quantity), cancellationToken);
             
        }
        public async Task CreateBurstDockingAsync(int customerId,int warehouseId, string supplyOrderNumber,
        GetOrdersResult ordersResult,
        ProductEntity productEntity,
        bool haveStock,
        CancellationToken cancellationToken = default)
        {
            var burstDocking = new BurstDocking
            {
                WarehouseId = warehouseId,
                CustomerId = customerId,
                SupplyOrderNumber = supplyOrderNumber,
                OrderNumber = ordersResult?.OrderNumber ?? string.Empty,
                ProductCode = productEntity?.ProductCode ?? string.Empty,
                BarCode = productEntity?.BarCode,
                ExternalCode = productEntity?.ProductCodeExternal,
                BarCodeInternal = productEntity?.BarCodeInternal,
                CreatedDate = DateTime.Now,
                Stock = haveStock ? 1 : 0,
                State = 0,
                Doubloon = 0
            };

            await repository.AddAsync(burstDocking, saveChanges: false, cancellationToken: cancellationToken);
        }

        public async Task PrintReceptionParcelAsync(string productCode, int parcelQuantity, string printerName)
        {
            PrinterAddressResult? printerAddressResult  = await printService.GetPrinterByNameAsync(printerName, CancellationToken.None);
            await printService.ProductBarCodeAsync(printerAddressResult!.Url, printerName, productCode, parcelQuantity);
        }
        public async Task GenerateCrossdockingAsync(string supplyOrderNumber, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string printerParcelName = userContext.PrinterParcelName;
            await repository.ExecuteInTransactionAsync(async () =>
            {
                await UpdateQuantityMovementAsync(customerId,1, cancellationToken);
                var lockResult = await toolsService.HaveLockRecordAsync(new HaveLockRecordRequest
                {
                    CustomerId = customerId,
                    Login = "",
                    LockType = "Crossdocking",
                    Identifiant = "",
                    Delay = 20
                }, cancellationToken);
                if (!String.IsNullOrEmpty(lockResult.Item1))
                {
                  throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClientLockedForBatch, cancellationToken);
                }
                await parcelingService.LockRecordAsync(new Application.Features.Parcel.Get.LockRecord
                {
                    Identifiant = "",
                    LockType = "Crossdocking",
                    Login = login,
                    CustomerId = customerId,
                }, true, cancellationToken);
                if (await BurstDockingHaveSupplyOrderAsync(customerId,supplyOrderNumber,cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CrossdockingAlreadyGenerated, cancellationToken);
                }
                CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId , cancellationToken);
                var supplyOrderData = await repository.GetQuery<SupplierOrderRetail>()
                   .Where(s => s.CustomerId == customerId && s.OrderNumber == supplyOrderNumber)
                   .Select(s => new
                   {
                       s.ProductCode,
                       AvailableQuantity = s.InitialQuantity - s.CurrentQuantity - s.DockingQuantity
                   })
                   .ToDictionaryAsync(s => s.ProductCode!, s => s.AvailableQuantity, cancellationToken);

                List<GetOrdersResult> ordersResult =await GetOrdersByStateAsync(customerId, "10", "0",cancellationToken);
                foreach (GetOrdersResult order in ordersResult)
                {
                    bool haveStock = false;
                    List<OrderLineResponse> orderLineResults = await GetOrderLinesAsync(customerId, order.OrderNumber ,cancellationToken);
                    bool orderLinesValidate = true;
                    foreach (OrderLineResponse orderLineResult in orderLineResults)
                    {
                        int requiredQuantity = orderLineResult.Quantity - orderLineResult.ReservedQuantity;

                        if (orderLineResult.ReservedQuantity > 0)
                        {
                            haveStock = true;
                        }
                        if (requiredQuantity > 0)
                        {
                            if (!supplyOrderData.TryGetValue(orderLineResult.Code, out int availableQuantity) ||
                                availableQuantity < requiredQuantity)
                            {
                                orderLinesValidate = false;
                                break;
                            }
                        }
                    }

                    if (orderLinesValidate)
                    {
                        foreach (OrderLineResponse orderLineResult in orderLineResults)
                        {
                            await UpdateSupplyOrderProductCrossdockingAsync(customerId, supplyOrderNumber, orderLineResult.Code, orderLineResult.Quantity - orderLineResult.ReservedQuantity);
                            ProductEntity? productEntity = await returnService.ToolsGetProductRetailAsync(customerId, orderLineResult.Code);
                            for (int i = 1; i <= orderLineResult.Quantity - orderLineResult.ReservedQuantity; i++)
                            {
                                await CreateBurstDockingAsync(customerId, customerInfoResults!.WarehouseId, supplyOrderNumber, order, productEntity!, haveStock);
                            }
                        }
                        await quickAccessService.UpdateOrderStateAsync( customerId, order.OrderNumber, "100" ,cancellationToken);
                        CreateOrderEventCommand command = new CreateOrderEventCommand
                        {
                            OrderNumber = order.OrderNumber,
                            EventCode = "20",
                            Comment = "Lancement crossdocking",
                            OrderState = "100",
                            LockCode = "0",
                        };
                        await quickAccessService.CreateOrderEventAsync(command, true, cancellationToken);
                    }
                }
                await repository.SaveChangesAsync(cancellationToken);
                await PrintReceptionParcelAsync(supplyOrderNumber, 2, printerParcelName);
            }, cancellationToken);
        }
    }
}
