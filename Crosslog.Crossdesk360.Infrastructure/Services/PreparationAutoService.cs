using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Preparer;
using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Reprint;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults.PreparationAuto;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Crosslog.Crossdesk360.Resources.Resources;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PreparationAutoService(
        IGlobalCustomerRepository repository,
        ICustomExceptionService customExceptionService,
        IPrelevementService prelevementService,
        IPrinterService printerService,
        IGlobalCustomerService globalCustomerService,
        IToolsService toolsService,
        IParcelingService parcelingService,
        IPreTriService preTriService,
        IAffectationMeubleService affectationMeubleService,
        IProductSheetService productSheetService,
        IOrderBoxService orderBoxService,
        IAuthService authService,
        IOrderService orderService,
        IIdentificationOrderService identificationOrderService,
        IQuickAccessService quickAccessService,
        IReturnService returnService,
        IMailService mailService,
        IUserContext userContext
        ) : IPreparationAutoService
    {
        public async Task<PreparerResult> PreparerAsync(PreparerCommand command, CancellationToken cancellationToken)
        {
            int changeCustomerId = await prelevementService.GetBurstCustomerIdAsync(command.BurstId, false, cancellationToken);
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int customerId = userContext.CustomerId;
            string printerParcelName = userContext.PrinterParcelName;

            var url = await printerService.GetPrinterByNameAsync(printerParcelName, cancellationToken);
            AutomaticBurstRequest request = new()
            {
                BurstId = command.BurstId,
                Login = login,
                PackageType = command.PackageType,
                PrinterDocumentUrl = url.Url,
                PrinterParcelName = url.Name,
                PrintDocumentName = command.PrintDocument == "0" ? "" : url.Name,
                PrinterParcelFormat = url.Format,
                CustomerId = customerId
            };
            string report = await AutomaticBurstAsync(request, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return new PreparerResult
            {
                ChangeCustomerId = changeCustomerId,
                Report = report
            };
        }
        public async Task<bool> ReprintAsync(ReprintCommand command, CancellationToken cancellationToken)
        {
            string printerParcelName = userContext.PrinterParcelName;
            var url = await printerService.GetPrinterByNameAsync(printerParcelName, cancellationToken);
            ReprintRequest request = new()
            {
                Rafale = command.Rafale,
                PrinterDocumentUrl = url.Url,
                PrinterParcelName = url.Name,
                PrintDocumentName = command.PrintDocument == "0" ? "" : url.Name,
            };
            await ReprintAsync(request, cancellationToken);
            return true;
        }
        private async Task<string> AutomaticBurstAsync(AutomaticBurstRequest request, CancellationToken cancellationToken)
        {
            return await repository.ExecuteInTransactionAsync<string>(async () =>
            {
                var burst = await GetBurstIfExistAsync(request.BurstId, cancellationToken);
                await ManageLockAutomaticBurstAsync(request.BurstId, cancellationToken);

                try
                {
                    var customer = await globalCustomerService.GetCustomerByIdAsync(burst.CustomerId, cancellationToken)
                        ?? throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotFound, cancellationToken);
                    var burstRetails = await GetBurstRetailAsync(request.BurstId, cancellationToken);

                    if (burstRetails.Any(x => x.PickingBlocked == 1 || x.PickingBlocked == 2))
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OneMoreResuppliesIsOnSameBatch, cancellationToken);
                    }

                    List<string> orderNumbers = [.. burstRetails.Where(x => !string.IsNullOrWhiteSpace(x.OrderNumber)).Select(x => x.OrderNumber).Distinct()];
                    if (orderNumbers.Count == 0)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNumbersNotFound, cancellationToken);
                    }

                    var orderNature = await GetOrderNatureAsync(burst.CustomerId, orderNumbers[0], cancellationToken);

                    if (await globalCustomerService.GetParameterValueAsync(burst.CustomerId, "order_identical_prep_auto_req", cancellationToken, orderNature: orderNature?.ToString() ?? "") == "0")
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstDoesNotOriginateFromSameProduct, cancellationToken);
                    }
                    var orderLines = await GetOrderLineAsync(burst.CustomerId, orderNumbers[0], cancellationToken);
                    var prodData = await GetProductDataAsync(burst.CustomerId, orderLines, cancellationToken);
                    await PreparationDocumentAsync(new PreparationDocumentRequestModel
                    {
                        PrinterUrl = request.PrinterDocumentUrl,
                        printerName = request.PrinterParcelName,
                        Quantities = prodData.OrderProductQuantities,
                        ProductCodes = prodData.OrderProductCodes,
                        ProductLabels = prodData.OrderProductNames,
                        BurstId = request.BurstId,
                        OrderCount = orderNumbers.Count.ToString(CultureInfo.InvariantCulture),
                        ParcelCount = orderNumbers.Count + 2
                    }, cancellationToken);

                    List<string?> productCodes = [.. burstRetails.Where(x => !string.IsNullOrWhiteSpace(x.ProductCode)).Select(x => x.ProductCode!.Trim()).Distinct()];
                    var products = await GetProductsAsync(customer.CustomerId, productCodes!);
                    if (burst.State == "10")
                    {
                        await affectationMeubleService.UpdateBurstSortingStartIndicatorAsync(burst.BurstId, request.Login, true, cancellationToken);
                        await preTriService.UpdateBurstStateAsync(burst.BurstId, "30", request.Login, true, cancellationToken);

                        if (await globalCustomerService.GetParameterValueAsync(customer.CustomerId, "BULK_PICKING_AUTOMATIC_BURST", cancellationToken, orderNature: null) == "1")
                        {
                            await CreateStockEventsForBurstAsync(burst.BurstId, request.Login);
                            await RetreiveQuantitiesFromLocationsAndOpenFreeOnesByBurstAsync(burst.BurstId);
                            await ManageRestockByBurstAsync(customer, burst.BurstId, cancellationToken);
                            await RemoveQuantityStockAndReservedProductsByBurstAsync(burst.BurstId);
                            await AddQuantityPickedSortedForAllBurstRetailsToBurstAsync(burst.BurstId, request.Login);
                            await UpdateOrdersPickingAndSortingDatesForBurstAsync(burst.BurstId);
                            var prefixBoxNumber = $"BAC_{customer.Code}_";
                            await CreateOrderBoxesByBurstAsync(burst.BurstId, prefixBoxNumber);
                        }
                        else
                        {
                            await ProcessBurstStockAdjustmentsAsync(new ProcessBurstStockAdjustmentsRequest
                            {
                                CustomerId = customer.CustomerId,
                                CustomerCode = customer.Code,
                                OrderNumbers = orderNumbers,
                                BurstCustomerId = burst.CustomerId,
                                BurstRetails = burstRetails,
                                Login = request.Login,
                                Rafale = request.BurstId
                            }, cancellationToken);
                        }
                        return await ProcessParcelPreparationAsync(new ProcessParcelPreparationRequest
                        {
                            AutoRequest = request,
                            BurstCustomerId = burst.CustomerId,
                            Products = products,
                            Customer = customer,
                            ProdData = prodData,
                            OrderNumbers = orderNumbers
                        }, cancellationToken);
                    }
                    return "";
                }
                finally
                {
                    await toolsService.UnLockRecordAsync(request.CustomerId, AppConsts.PreparationAutoConsts.RAFALE, request.BurstId.ToString(CultureInfo.InvariantCulture), cancellationToken);
                }
            }, cancellationToken);
        }
        private async Task ProcessBurstStockAdjustmentsAsync(ProcessBurstStockAdjustmentsRequest request, CancellationToken cancellationToken)
        {
            var locationIds = request.BurstRetails.Where(x => x.LocationId.HasValue).Select(x => x.LocationId.Value).Distinct().ToList();

            var locations = await repository.GetQuery<Location>()
                .Where(x => locationIds.Contains(x.LocationId))
                .ToDictionaryAsync(x => x.LocationId, cancellationToken);

            foreach (var burstRetail in request.BurstRetails)
            {
                int locId = burstRetail.LocationId!.Value;

                locations.TryGetValue(locId, out var location);

                await prelevementService.RetreiveStockReservedForLocationAsync(locId, burstRetail.Quantity, true, cancellationToken);
                await prelevementService.ManageRestockAsync(request.CustomerId, burstRetail.ProductCode, true, cancellationToken);
                var locationQty = await productSheetService.GetLocationGlobalQuantityAsync(locId, cancellationToken);
                if (locationQty.Quantity < 1)
                {
                    await productSheetService.OpenFreeLocationGlobalAsync(locId, true, cancellationToken);
                }
                await prelevementService.RemoveQuantityStockAndReservedProductAsync(request.BurstCustomerId, burstRetail.ProductCode, burstRetail.Quantity, true, cancellationToken);
                int quantityStock = await productSheetService.GetProductQuantityAsync(request.BurstCustomerId, burstRetail.ProductCode, cancellationToken);

                await prelevementService.CreateStockEventAsync(new CreateStockEventRequest
                {
                    MovementCode = "30",
                    Source = burstRetail.OrderNumber,
                    ProductCode = burstRetail.ProductCode,
                    StockQuantity = quantityStock,
                    MovementStock = burstRetail.Quantity,
                    Comment = "",
                    Login = request.Login,
                    Location = location?.Code ?? "",
                    LocationCible = "",
                    CustomerId = request.BurstCustomerId,
                    SupplierArrivalRetailId = "",
                    ProductVariantQuantity = 1,
                    SupplierArrivalRetailDate = null
                }, true, cancellationToken);

                await AddQuantityPickedSortedToBurstAsync(new AddQuantityPickedSortedToBurstRequestModel
                {
                    BurstId = request.BurstCustomerId,
                    ProductCode = burstRetail.ProductCode,
                    OrderNumber = burstRetail.OrderNumber,
                    Quantity = burstRetail.Quantity,
                    LocationId = burstRetail.LocationId,
                    Login = request.Login
                }, cancellationToken);
            }
            foreach (string orderNumber in request.OrderNumbers)
            {
                var boxNumber = $"BAC_{request.CustomerCode}_{orderNumber}";
                await orderBoxService.CreateOrderBoxAsync(request.BurstCustomerId, boxNumber, orderNumber, cancellationToken);
                await prelevementService.UpdateOrderDatePreleveAsync(request.BurstCustomerId, orderNumber, true, cancellationToken);
                await preTriService.UpdateOrderDateTrieAsync(request.BurstCustomerId, orderNumber, true, cancellationToken);
            }
            await prelevementService.CloseBurstAsync(request.Rafale, true, null, cancellationToken);
            await UpdateBurstSortingEndIndicatorAsync(request.Rafale, cancellationToken);
        }
        private async Task<OrderProductResult> GetProductDataAsync(int customerId, List<OrderLine> orderLines, CancellationToken cancellationToken)
        {
            var codes = orderLines
                .Where(x => !string.IsNullOrWhiteSpace(x.ProductCode))
                .Select(x => x.ProductCode!)
                .Distinct()
                .ToList();

            // fetch once
            var productLookup = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId
                            && p.ProductCode != null
                            && codes.Contains(p.ProductCode)
                            && (p.Type == 'P'))
                .ToDictionaryAsync(p => p.ProductCode!, cancellationToken);

            var orderProductCodes = new List<string>();
            var orderProductNames = new List<string>();
            var orderProductQuantities = new List<string>();

            foreach (var line in orderLines)
            {
                if (string.IsNullOrWhiteSpace(line.ProductCode))
                    continue;

                if (productLookup.TryGetValue(line.ProductCode!, out var product))
                {
                    orderProductCodes.Add(product.ProductCode ?? string.Empty);
                    orderProductNames.Add(product.ProductName ?? string.Empty);
                    orderProductQuantities.Add(line.Quantity?.ToString(CultureInfo.InvariantCulture) ?? string.Empty);
                }
            }
            int count = orderProductCodes.Count;
            int pad = (6 - (count % 6)) % 6;
            orderProductCodes.AddRange(Enumerable.Repeat(" ", pad));
            orderProductNames.AddRange(Enumerable.Repeat(" ", pad));
            orderProductQuantities.AddRange(Enumerable.Repeat(" ", pad));

            return new OrderProductResult
            {
                OrderProductCodes = orderProductCodes,
                OrderProductNames = orderProductNames,
                OrderProductQuantities = orderProductQuantities
            };
        }
        private async Task<string> ProcessParcelPreparationAsync(ProcessParcelPreparationRequest request, CancellationToken cancellationToken)
        {
            string message = "";
            var orders = await repository.GetQuery<Order>()
                .Where(o => o.CustomerId == request.BurstCustomerId &&
                            request.OrderNumbers.Contains(o.OrderNumber))
                .ToListAsync(cancellationToken);

            var orderlines = await GetOrderByOrderLinesAsync(request.Customer.CustomerId, request.OrderNumbers, cancellationToken);
            var productLookup = request.Products.ToDictionary(p => p.ProductCode!, p => p);
            foreach (var order in orders.OrderBy(x => x.CarrierCode))
            {
                try
                {
                    if (order.StateCode != "101")
                        continue;

                    var lines = orderlines.Where(x => x.OrderNumber == order.OrderNumber).ToList();
                    if (lines.Count == 0)
                        continue;

                    var finishPack = new FinishParcelingResult
                    {
                        CarrierCode = order.CarrierCode!,
                        CustomerId = request.Customer.CustomerId,
                        Login = request.AutoRequest.Login,
                        OrderNumber = order.OrderNumber,
                        PackageTypeLabel = request.AutoRequest.PackageType,
                        AddPackWeight = true
                    };
                    decimal packWeight = 0;

                    foreach (var line in lines)
                    {
                        if (!productLookup.TryGetValue(line.ProductCode!, out var product))
                            continue;

                        finishPack.PackRetailEntities.Add(new PackRetailEntity
                        {
                            ProductCode = product.ProductCode!,
                            Quantity = line.Quantity.GetValueOrDefault()
                        });

                        packWeight += product.CalculatedWeight.GetValueOrDefault() * line.Quantity.GetValueOrDefault();
                    }
                    finishPack.WeightEstablished = packWeight;

                    await CreatePackAsync(new CreatePackRequest
                    {
                        Customer = request.Customer,
                        OrderNumber = order.OrderNumber,
                        Login = request.AutoRequest.Login,
                        PrinterDocumentUrl = request.AutoRequest.PrinterDocumentUrl,
                        PrinterParcelName = request.AutoRequest.PrinterParcelName,
                        PrinterDocumentName = request.AutoRequest.PrintDocumentName,
                        PrinterParcelFormat = request.AutoRequest.PrinterParcelFormat
                    }, finishPack, cancellationToken);
                }
                catch (InvalidOperationException ex)
                {
                    message += $"Anomalie de colisage commande : {order.OrderNumber}{Environment.NewLine}";
                    message += ex.Message + Environment.NewLine + Environment.NewLine;
                }
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                message = AppConsts.PreparationAutoConsts.PREPAREBTNSUCCESSMESSAGE;
            }
            await PreparationDocumentAsync(new PreparationDocumentRequestModel
            {
                PrinterUrl = request.AutoRequest.PrinterDocumentUrl,
                printerName = request.AutoRequest.PrinterParcelName,
                Quantities = request.ProdData.OrderProductQuantities,
                ProductCodes = request.ProdData.OrderProductCodes,
                ProductLabels = request.ProdData.OrderProductNames,
                BurstId = request.AutoRequest.BurstId,
                OrderCount = request.OrderNumbers.Count.ToString(CultureInfo.InvariantCulture),
                ParcelCount = request.OrderNumbers.Count + 2
            }, cancellationToken);

            return message;
        }
        private async Task<Burst> GetBurstIfExistAsync(int rafale, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>()
                .Where(x => x.BurstId == rafale)
                .FirstOrDefaultAsync(cancellationToken) ?? throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExist, cancellationToken);
        }
        private async Task ManageLockAutomaticBurstAsync(int rafale, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            var lockResult = await toolsService.HaveLockRecordAsync(new HaveLockRecordRequest
            {
                CustomerId = customerId,
                Login = "",
                LockType = AppConsts.PreparationAutoConsts.RAFALE,
                Identifiant = rafale.ToString(CultureInfo.InvariantCulture),
                Delay = 45
            }, cancellationToken);

            if (!String.IsNullOrEmpty(lockResult.Item1))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClientLockedForBatch, cancellationToken);
            }
            await parcelingService.LockRecordAsync(new Application.Features.Parcel.Get.LockRecord
            {
                CustomerId = customerId,
                Login = "",
                LockType = AppConsts.PreparationAutoConsts.RAFALE,
                Identifiant = rafale.ToString(CultureInfo.InvariantCulture)
            }, true, cancellationToken);
        }
        private async Task<List<BurstRetail>> GetBurstRetailAsync(int rafale, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x => x.BurstId == rafale).ToListAsync(cancellationToken);
        }
        private async Task<char?> GetOrderNatureAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Order>().
                Where(x => x.CustomerId == customerId &&
                x.OrderNumber == orderNumber).
                Select(x => x.OrderNature).
                FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<List<OrderLine>> GetOrderLineAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderLine>()
                .Where(x => x.CustomerId == customerId
                && x.OrderNumber == orderNumber)
                .ToListAsync(cancellationToken);
        }
        private async Task<List<Product>> GetProductsAsync(int customerId, List<string> productCodes)
        {
            var productLookup = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId
                    && p.ProductCode != null
                    && productCodes.Contains(p.ProductCode))
                .ToDictionaryAsync(p => p.ProductCode!);

            var products = new List<Product>();

            foreach (var code in productCodes)
            {
                if (productLookup.TryGetValue(code, out var product))
                {
                    products.Add(product);
                }
                else
                {
                    products.Add(new Product
                    {
                        CustomerId = customerId,
                        ProductCode = code
                    });
                }
            }
            return products;
        }
        private async Task CreateStockEventsForBurstAsync(int burstId, string login)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_EVENTSTOCK_FOR_BURST_CREATE;
            var sqlParams = new MySqlParameter[]
            {
                new(AppConsts.PreparationAutoConsts.BURST_ID, burstId),
                new(AppConsts.PreparationAutoConsts.LOGIN, login),
                new(AppConsts.PreparationAutoConsts.EVENT_DATE, DateTime.Now.Date),
                new(AppConsts.PreparationAutoConsts.EVENT_TIME, DateTime.Now.TimeOfDay)
            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task RetreiveQuantitiesFromLocationsAndOpenFreeOnesByBurstAsync(int burstId)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_LOCATION_RETREIVE_RESERVED_QUANTITY_BULK_UPDATE;
            var sqlParams = new object[]
            {
                new MySqlParameter(AppConsts.PreparationAutoConsts.BURST_ID, burstId)
            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task ManageRestockByBurstAsync(CustomerInfoResult customer, int burstId, CancellationToken cancellationToken)
        {
            var ProductsNeedingRestock = await GetProductsNeedingRestockByBurstAsync(burstId, cancellationToken);
            if (ProductsNeedingRestock.Count > 0)
            {
                await CreateRestockByBurstAsync(customer.WarehouseId, ProductsNeedingRestock, cancellationToken);
                string phoneStockManager = await globalCustomerService.GetParameterValueAsync(customer.CustomerId, "phone_stock_manager", cancellationToken);

                if (!string.IsNullOrEmpty(phoneStockManager))
                {
                    int restockCount = await prelevementService.GetPendingRestockCountAsync(customer.CustomerId, cancellationToken);
                    //Sms.Send("Reappro " + customer.Code, phoneStockManager, restockCount.ToString() + " réapprosionnements sont en attentes");

                }
            }
        }
        private async Task<List<ProductsNeedingRestockEFQueryResult>> GetProductsNeedingRestockByBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_PRODUCTS_NEEDING_RESTOCK_FOR_BURST_GET;
            var sqlParams = new MySqlParameter[]
            {
                new(AppConsts.PreparationAutoConsts.BURST_ID, burstId),
            };
            return await repository.GetSqlQuery<ProductsNeedingRestockEFQueryResult>(sql, sqlParams).ToListAsync(cancellationToken);
        }
        private async Task CreateRestockByBurstAsync(int warehouseId, List<ProductsNeedingRestockEFQueryResult> products, CancellationToken cancellationToken)
        {
            if (products.Count == 0)
            {
                return;
            }
            List<Restock> restock = [];
            foreach (var product in products)
            {
                restock.Add(new Restock
                {
                    WarehouseId = warehouseId,
                    CustomerId = product.CustomerId,
                    ProductCode = product.ProductCode,
                    CreatedDate = DateTime.Now
                });
            }
            await repository.AddRangeAsync<Restock>(restock, cancellationToken: cancellationToken);
        }
        private async Task RemoveQuantityStockAndReservedProductsByBurstAsync(int burstId)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_REMOVESTOCK_RESERVED_PRODUCT_BY_BURST_UPDATE;
            var sqlParams = new MySqlParameter[]
            {
                new(AppConsts.PreparationAutoConsts.BURST_ID, burstId),
                new(AppConsts.PreparationAutoConsts.LAST_PICKING_DATE, DateTime.Now),
            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task AddQuantityPickedSortedForAllBurstRetailsToBurstAsync(int burstId, string login)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_BURST_RETAIL_PICKED_AND_SORTED_QUANTITIES_UPDATE;
            var sqlParams = new MySqlParameter[]
            {
                new("@PickingTime", DateTime.Now),
                new("@Login", login),
                new("@BurstId", burstId),
            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task UpdateOrdersPickingAndSortingDatesForBurstAsync(int burstId)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_ORDERS_PICKING_AND_SORTING_DATES_BY_BURST_UPDATE;
            var sqlParams = new MySqlParameter[]
            {
                new(AppConsts.PreparationAutoConsts.BURST_ID, burstId),
                new(AppConsts.PreparationAutoConsts.PICKING_DATE, DateTime.Now)

            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task CreateOrderBoxesByBurstAsync(int burstId, string boxNumber)
        {
            var sql = PreparationAutoSqlQueryBuilder.SQL_ORDER_BOXES_FOR_BURST_CREATE;
            var sqlParams = new MySqlParameter[]
            {
                new(AppConsts.PreparationAutoConsts.PREFIX_BOX_NUMBER, boxNumber),
                new(AppConsts.PreparationAutoConsts.BURST_ID, burstId),
                new(AppConsts.PreparationAutoConsts.CREATED_DATE, DateTime.Now)

            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        public async Task AddQuantityPickedSortedToBurstAsync(AddQuantityPickedSortedToBurstRequestModel request, CancellationToken cancellationToken)
        {
            List<BurstRetail> burstRetails = await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == request.BurstId
                && x.ProductCode == request.ProductCode
                && x.OrderNumber == request.OrderNumber
                && x.LocationId == request.LocationId
                && x.PickingBlocked == 0).ToListAsync(cancellationToken);

            foreach (var burstRetail in burstRetails)
            {
                burstRetail.PickedQuantity = burstRetail.PickedQuantity + request.Quantity;
                burstRetail.SortedQuantity = burstRetail.SortedQuantity + request.Quantity;
                burstRetail.PickingTime = DateTime.Now;
                burstRetail.SortingTime = DateTime.Now;
                burstRetail.PickingLogin = request.Login;
                burstRetail.SortingLogin = request.Login;
            }
            await repository.UpdateRangeAsync<BurstRetail>(burstRetails, cancellationToken: cancellationToken);
        }
        private async Task UpdateBurstSortingEndIndicatorAsync(int burstId, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x => x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
            if (burst != null)
            {
                burst.SortingEnd = DateTime.Now;
                await repository.UpdateAsync<Burst>(burst, cancellationToken: cancellationToken);
            }
        }
        private async Task CreatePackAsync(CreatePackRequest request, FinishParcelingResult packResult, CancellationToken cancellationToken)
        {
            string token = await authService.GetWarehouseAuthTokenAsync(cancellationToken);
            if (string.IsNullOrEmpty(token))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InvalidToken, cancellationToken);

            FinishParcelingCommand command = new FinishParcelingCommand()
            {
                CustomerId = request.Customer.CustomerId,
                CustomerGuid = Guid.Parse(request.Customer.Guid),
                BoxNumber = "BAC_" + request.Customer.Code + "_" + request.OrderNumber,
                CustomerCode = request.Customer.Code,
                PackEntities = [packResult],
                UserName = request.Customer.ShipmentUser,
                UserPassword = request.Customer.ShipmentPassword,
                CurrentBurstGlobalId = -1,
                Zone = string.Empty,
                PrinterUrl = request.PrinterDocumentUrl,
                PrinterParcelName = request.PrinterParcelName,
                PrinterDocumentName = request.PrinterDocumentName,
                PrinterParcelFormat = request.PrinterParcelFormat,
                BasePreparationColisage = "0",
                GenerateDocumentLancement = "1",
                FinColisageAuto = "1",
                ColisAssurance = "0",
                PrinterDocumentSpeciauxName = "",
                PackTotal = "0",
                CurrentNumberPack = "",
                BurstId = 0,
                CustomerMail = request.Customer.CustomerEmail,
                ProductEntities = [],
                PrintTransaction = false,
                PalletList = 0,
                PackingList = 0,
                CrossDesk360User = request.Login,
            };

            PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterParcelName, cancellationToken);
            command.PrinterUrl = printer?.Url ?? string.Empty;
            command.CrossDesk360User = request.Login;
            await parcelingService.FinishParcelingAsync(command, token, cancellationToken);
        }
        private async Task ReprintAsync(ReprintRequest request, CancellationToken cancellationToken)
        {
            var burst = await GetBurstIfExistAsync(request.Rafale, cancellationToken);
            var burstRetails = await GetBurstRetailAsync(request.Rafale, cancellationToken);
            List<string> orderNumbers = [.. burstRetails.Select(x => x.OrderNumber).Distinct()];
            foreach (string orderNumber in orderNumbers)
            {
                if (!string.IsNullOrEmpty(request.PrintDocumentName))
                {
                    await PrintDocumentAsync(new PrintDocumentRequest
                    {
                        CustomerId = burst.CustomerId,
                        OrderNumber = orderNumber,
                        PrinterDocumentUrl = request.PrinterDocumentUrl,
                        PrinterParcelName = request.PrinterParcelName,
                        PrintDocumentName = request.PrintDocumentName,
                        AlertGiftCard = false,
                        PrintPackDocuments = true,
                        IsDigitInvoice = 0,
                        DetectedAsPrintableOrder = null
                    }, cancellationToken);
                }
                var order = await orderService.GetOrderByNumberAsync(burst.CustomerId, orderNumber, cancellationToken);
                var packs = await GetPacksByOrderNumberAsync(burst.CustomerId, orderNumber, cancellationToken);
                foreach (var pack in packs)
                {
                    await PrintParcelAsync(pack.ParcelId, request.PrinterDocumentUrl, request.PrinterParcelName, pack.PackNumber, order, cancellationToken);
                }
            }
        }
        private async Task PreparationDocumentAsync(PreparationDocumentRequestModel request, CancellationToken cancellationToken)
        {
            string content = PrinterResourceZpl.PreparationDocument;
            int pagesCount = (int)Math.Ceiling((double)request.Quantities.Count / 6);

            for (int j = 0; j < pagesCount; j++)
            {
                Dictionary<string, string> values = new Dictionary<string, string>()
                {
                    { AppConsts.PreparationAutoConsts.BURST, request.BurstId.ToString(CultureInfo.InvariantCulture) },
                    { AppConsts.PreparationAutoConsts.ORDER_COUNT, request.OrderCount },
                    { AppConsts.PreparationAutoConsts.PARCEL_COUNT, request.ParcelCount.ToString(CultureInfo.InvariantCulture) },
                };

                for (int i = j * 6 + 1; i <= (j + 1) * 6; i++)
                {
                    int idx = i % 6;
                    if (idx == 0)
                    {
                        idx = 6;
                    }
                    values.Add(AppConsts.PreparationAutoConsts.QTE + idx.ToString(CultureInfo.InvariantCulture), request.Quantities[i - 1].ToString().Replace('"', ' '));
                    values.Add(AppConsts.PreparationAutoConsts.PRODUCT_CODE + idx.ToString(CultureInfo.InvariantCulture), request.ProductCodes[i - 1].ToString().Replace('"', ' '));
                    values.Add(AppConsts.PreparationAutoConsts.PRODUCT_LABEL + idx.ToString(CultureInfo.InvariantCulture), request.ProductLabels[i - 1].ToString().Replace('"', ' '));
                }
                values.Add(AppConsts.PreparationAutoConsts.PAGE, $"{j + 1}/{pagesCount}");
                await printerService.PrintDocumentAsync(request.PrinterUrl, request.printerName, content, values, 1, cancellationToken);
            }
        }
        private async Task PrintDocumentAsync(PrintDocumentRequest request, CancellationToken cancellationToken)
        {
            var documents = await GetOrderDocumentsAsync(request.CustomerId, request.OrderNumber, cancellationToken);

            if (documents == null || documents.Count == 0)
                return;

            if (!request.PrintPackDocuments)
            {
                foreach (var doc in documents)
                    doc.TemporaryPackId = null;
            }

            var excludedTypes = new List<string> { AppConsts.PreparationAutoConsts.GIFT_CARD, AppConsts.PreparationAutoConsts.RETURN_PARCEL };
            if (request.IsDigitInvoice == 1)
            {
                excludedTypes.Add(AppConsts.PreparationAutoConsts.INVOICE);
                excludedTypes.Add(AppConsts.PreparationAutoConsts.INVOICE_CARRIER);
            }
            else if (request.IsDigitInvoice == 2)
            {
                excludedTypes.Add(AppConsts.PreparationAutoConsts.INVOICE);
            }

            var a4Documents = PreparationHelper.ExtractA4Documents(documents, excludedTypes);
            await ManageTracingDetectingPrintableOrder(a4Documents, request.DetectedAsPrintableOrder, request.CustomerId, request.OrderNumber, cancellationToken);

            ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(request.CustomerId, cancellationToken);
            string username = credentials?.Username ?? string.Empty;
            string password = credentials?.Password ?? string.Empty;
            string baseUrl = request.PrinterDocumentUrl + AppConsts.PreparationAutoConsts.CROSS_DOCUMENT_PATH;

            foreach (var doc in a4Documents)
            {
                await orderService.CallPrintDocumentByIdAsync(baseUrl, request.PrintDocumentName, 2, new Guid(doc.DocumentId), 1, username, password);
            }

            foreach (var doc in documents)
            {
                switch (doc.DocumentType.ToUpper(CultureInfo.InvariantCulture))
                {
                    case AppConsts.PreparationAutoConsts.GIFT_CARD:
                        if (request.AlertGiftCard)
                        {
                            Dictionary<string, string> errorParams = new()
                            {
                                { "{0}", request.CustomerId.ToString(CultureInfo.InvariantCulture) },
                            };
                            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PleaseLoadGiftForCustomer, errorParams, cancellationToken);
                        }
                        await orderService.CallPrintDocumentByIdAsync(baseUrl, request.PrinterDocumentSpeciauxName, 1, new Guid(doc.DocumentId), 1, username, password);
                        break;

                    case AppConsts.PreparationAutoConsts.RETURN_PARCEL:
                        await orderService.CallPrintDocumentByIdAsync(baseUrl, request.PrinterParcelName, 1, new Guid(doc.DocumentId), 1, username, password);
                        break;
                }
            }
        }
        private async Task<List<OrderDocument>> GetOrderDocumentsAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderDocument>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .ToListAsync(cancellationToken);
        }
        private async Task ManageTracingDetectingPrintableOrder(IEnumerable<OrderDocument> a4Documents, bool? detectedAsPrintableOrder, int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            if (!detectedAsPrintableOrder.HasValue)
                return;

            var printable = a4Documents.Any(x => x.Copies > 0);

            if (printable == detectedAsPrintableOrder.Value)
                return;

            var printableDocs = a4Documents.Where(x => x.Copies > 0).Select(x => x.DocumentType);

            var tracing = new TracingGenericResult
            {
                Type = TracingType.DetectPrintableOrderFailure,
                CustomerId = customerId,
                EntityId = orderNumber,
                EntityFieldName = AppConsts.PreparationAutoConsts.ORDER_NUMBER,
                TracingText = detectedAsPrintableOrder.Value
                    ? AppConsts.PreparationAutoConsts.DETECTION_TRUE_PRINTED_FALSE
                    : $"DetectionFalse;PrintedTrue;{string.Join(",", printableDocs)}"
            };

            await DoTraceAsync(tracing, cancellationToken);
        }
        private async Task DoTraceAsync(TracingGenericResult result, CancellationToken cancellationToken)
        {
            PreparationHelper.AssignSessionInfoIfNotSet(result);
            await identificationOrderService.DoTraceAsync(result, cancellationToken);
        }
        private async Task<List<Pack>> GetPacksByOrderNumberAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Pack>().Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber).ToListAsync(cancellationToken) ?? [];
        }
        private async Task PrintParcelAsync(string parcelId, string url, string parcelName, string packNumber, Order order, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            if (order.InstructionDocumentsBlocking != 0)
            {
                await ManageInstructionDocumentaireForPackAsync(packNumber, url, parcelName, order, cancellationToken);
            }
            else
            {
                ShipmentResult? credentials = await quickAccessService.GetShipmentCredentialsAsync(customerId, cancellationToken);
                string username = credentials?.Username ?? string.Empty;
                string password = credentials?.Password ?? string.Empty;
                string baseUrl = url + AppConsts.PreparationAutoConsts.CROSS_DOCUMENT_PATH;
                await orderService.CallPrintDocumentByIdAsync(baseUrl, parcelName, 1, new Guid(parcelId), 1, username, password);
            }
        }
        private async Task ManageInstructionDocumentaireForPackAsync(string packNumber, string url, string parcelName, Order order, CancellationToken cancellationToken)
        {
            var packs = new List<Pack> { new() { PackNumber = packNumber } };
            var customerCode = await returnService.GetCustomerCodeByIdAsync(order.CustomerId);

            await PrintDocumentInstructionAsync(packs, url, parcelName, customerCode, order, cancellationToken);
            await SendMailToCustomerForBlockedOrderDueToDocumentInstructionAsync(order, cancellationToken);
        }
        private async Task PrintDocumentInstructionAsync(List<Pack> packs, string url, string parcelName, string customerCode, Order order, CancellationToken cancellationToken)
        {
            var instruction = AppConsts.PreparationAutoConsts.WAITING_INSTRUCTION_TEXT;
            var pageNum = 1;
            var packCount = packs.Count;
            await SetVirtualDocumentAsPrintedAsync(order.CustomerId, order.OrderNumber, AppConsts.PreparationAutoConsts.TEMPORARY_LABEL, cancellationToken);

            foreach (var pack in packs)
            {
                var datePacking = order.PackDate is null ? DateTime.Today : (DateTime)order.PackDate;
                var pageNumber = $"{pageNum++}/{packCount}";
                string textToHexForZpl = ToolsHelper.TextToHexForZpl(instruction);
                await PrintDocumentInstruction(new PrintDocumentInstructionReqModel
                {
                    PrinterUrl = url,
                    PrinterName = parcelName,
                    PackNumber = pack.PackNumber,
                    OrderNumber = order.OrderNumber,
                    CustomerCode = customerCode,
                    Instruction = textToHexForZpl,
                    DateColisage = datePacking,
                    TemporaryPackId = pack.TemporaryPackId,
                    PageNumber = pageNumber
                }, cancellationToken);
            }
        }
        private async Task SetVirtualDocumentAsPrintedAsync(int customerId, string orderNumber, string documentType, CancellationToken cancellationToken)
        {
            var orderDocument = await repository.GetQuery<OrderDocument>()
                .Where(x =>
                    x.CustomerId == customerId &&
                    x.OrderNumber == orderNumber &&
                    x.DocumentType == documentType)
                .FirstOrDefaultAsync(cancellationToken);

            if (orderDocument != null)
            {
                if (!orderDocument.DocumentPrinted)
                {
                    orderDocument.DocumentPrinted = true;
                    await repository.UpdateAsync<OrderDocument>(orderDocument, cancellationToken: cancellationToken);
                }
            }
            else
            {
                orderDocument = new OrderDocument
                {
                    CustomerId = customerId,
                    OrderNumber = orderNumber,
                    DocumentType = documentType,
                    DocumentId = AppConsts.PreparationAutoConsts.EMPTY_GUID,
                    DocumentPrinted = true
                };
                await repository.AddAsync<OrderDocument>(orderDocument, cancellationToken: cancellationToken);
            }
        }
        private async Task SendMailToCustomerForBlockedOrderDueToDocumentInstructionAsync(Order order, CancellationToken cancellationToken)
        {
            var mailAdress = await globalCustomerService.GetParameterValueAsync(order.CustomerId, "mail_colisage_copie", cancellationToken);
            var mailObject = $"la commande n°{order.OrderNumber} est en « blocage expédition » ";

            string textMail = $@"La commande n°{order.OrderNumber} est bloquée à l’expédition,<br>
                nous attendons les consignes d'expédition spécifiques nécessaires.<br><br>
                Ci-dessous le lien Crossdesk afin de nous communiquer les instructions :<br><br>
                <a class=""btn btn-primary"" href=""{AppConsts.PreparationAutoConsts.MAINURL}/{AppConsts.PreparationAutoConsts.URL_DOCUMENT_INSTRUCTION_PAGE}"" target=""_blank"">
                    Consigne d'expédition
                </a>
            ";
            MailRequest mailRequest = new()
            {
                ToEmails = [mailAdress],
                CCEmails = [],
                Subject = mailObject,
                Body = textMail,
                Attachments = []
            };
            await mailService.SendEmailAsync(mailRequest);
        }
        private async Task PrintDocumentInstruction(PrintDocumentInstructionReqModel request, CancellationToken cancellationToken)
        {
            string content = PrinterResourceZpl.InstructionDocumentaire;
            Dictionary<string, string> values = new Dictionary<string, string>()
            {
                { "$INSTRUCTION", request.Instruction },
                { "$OrderNumber", request.OrderNumber },
                { "$Code", request.CustomerCode },
                { "$DateColisage", request.DateColisage.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                { "PackNumber", request.PackNumber },
                { "IndexColis", request.TemporaryPackId.ToString(CultureInfo.InvariantCulture) },
                { "$Page", request.PageNumber }
            };
            await printerService.PrintDocumentAsync(request.PrinterUrl, request.PrinterName, content, values, 1, cancellationToken);
        }
        private async Task<List<OrderLine>> GetOrderByOrderLinesAsync(int customerId, List<string> orderNumbers, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderLine>()
                    .Where(ol =>
                        ol.CustomerId == customerId &&
                        orderNumbers.Contains(ol.OrderNumber))
                    .OrderBy(ol => ol.OrderNumber)
                    .ToListAsync(cancellationToken);
        }
    }
}
