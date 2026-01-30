using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.ConditionnementProductCodeChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.Validate;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services.MonoProduct
{
    public class ConditionnementService(
        IGlobalCustomerRepository repository,
        IAffectationZoneService affectationZoneService,
        IToolsService toolsService,
        IProductSheetService productSheetService,
        IPrinterService printerService,
        IParcelingService parcelingService,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IUserContext userContext
        ) : IConditionnementService
    {
        public async Task<ConditionnementProductCodeChangeResult> ProductTextChangeAsync(ConditionnementProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            List<string> listOrderNumbersLocked = [];
            bool isCriticalLockDetected = false;
            (string Item1, string Item2) loginLock = ("", "");
            BurstGlobalResult burstGlobal;
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            do
            {
                burstGlobal = await affectationZoneService.GetOrderMonoRetailAsync(new OrderMonoRetailRequest
                {
                    WarehouseId = command.WarehouseId,
                    ProductCode = command.ProductCode,
                    PreparationZoneId = null,
                    ExceptOrderNumbers = []
                }, cancellationToken);

                if (burstGlobal == null)
                {
                    if (isCriticalLockDetected)
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ItemIsBeingPackagedByAnotherUser, cancellationToken);

                    if (!string.IsNullOrEmpty(loginLock.Item1))
                    {
                        Dictionary<string, string> errorParams = new()
                        {
                            { "{0}", loginLock.Item1 },
                        };
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.UserIsBeingPrePackagedForItem, errorParams, cancellationToken);
                    }

                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotCurrentlyBeingPackaged, cancellationToken);
                }
                if (burstGlobal.MustScanStockSupportRamasseMono == "1")
                {
                    Dictionary<string, string> errorParams = new()
                    {
                        { "{0}", burstGlobal.CustomerCode },
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PleaseScanSupportBeforeProceed, errorParams, cancellationToken);
                }
                var lockResult = await toolsService.HaveLockRecordAsync(new HaveLockRecordRequest
                    {
                        CustomerId = customerId,
                        Login = login,
                        LockType = AppConsts.Conditionnement.LOCK_TYPE,
                        Identifiant = burstGlobal.OrderNumber,
                        Delay = 15
                    }, cancellationToken);

                loginLock = (lockResult.Item1, lockResult.Item2);
                var isLock = await parcelingService.LockRecordAsync(new Application.Features.Parcel.Get.LockRecord
                    {
                        CustomerId = burstGlobal.CustomerId,
                        Login = login,
                        LockType = AppConsts.Conditionnement.LOCK_TYPE,
                        Identifiant = burstGlobal.OrderNumber,
                        IsCritical = true
                    }, false, cancellationToken);

                if (!string.IsNullOrEmpty(loginLock.Item1))
                {
                    listOrderNumbersLocked.Add(burstGlobal.OrderNumber);
                }
                else if (!loginLock.Item2.Equals(login, StringComparison.OrdinalIgnoreCase) &&
                    !isLock.IsSuccess)
                {
                    loginLock.Item1 = AppConsts.Conditionnement.IS_ALREADY_LOCKED;
                    listOrderNumbersLocked.Add(burstGlobal.OrderNumber);
                    isCriticalLockDetected = true;
                }

            } while (!string.IsNullOrEmpty(loginLock.Item1));

            Order order = await GetOrderInformationAsync(burstGlobal.CustomerId, burstGlobal.OrderNumber, cancellationToken)
                ?? throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderNumberUnknown, cancellationToken);

            if (await IsOrderPartialAsync(order.CustomerId, order.OrderNumber, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.WaitinCustomerDecisionPlacePackageInBtoBArea, cancellationToken);
            }
            if (await OrderBlockedAsync(order.CustomerId, order.OrderNumber, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderIsBlockedPackagingIsImpossible, cancellationToken);
            }

            command.ProductCode = await toolsService.GetProductCodeAsync(customerId, command.ProductCode, cancellationToken);
            List<ProductResult> products = await GetOrderProductsAsync(order.CustomerId, order.OrderNumber, command.ProductCode, cancellationToken);

            var multiPackTasks = products
                 .Where(p => !string.IsNullOrEmpty(p.ProductCode) && p.MultiPack == true)
                 .Select(async p =>
                 {
                     p.ProductComponents = await GetComponentCodesAsync(customerId, p.ProductCode, cancellationToken);
                 });

            var serialTasks = products
                .Where(p => !string.IsNullOrEmpty(p.ProductCode) && p.SerialNumber)
                .Select(async p =>
                {
                    p.SerialNumbers = await GetProductSerialNumbersAsync(
                        order.CustomerId,
                        order.OrderNumber,
                        p.ProductCode,
                        cancellationToken);
                });

            await Task.WhenAll(multiPackTasks.Concat(serialTasks));

            products = await ManagePickingLotsForBurstAsync(order, products, cancellationToken);

            ConditionnementProductCodeChangeResult result = new();
            if (products.Count > 0)
            {
                result = new ConditionnementProductCodeChangeResult
                {
                    ProductCode = products[0].ProductCode,
                    Packaging = products[0].PackageCode ??"",
                    Weight = products[0].Weight > 0 ? products[0].Weight : null,
                    CustomerId = order.CustomerId,
                };
            }
            await repository.SaveChangesAsync(cancellationToken);
            return result;
        }
        public async Task<bool> ValidateConditionnementAsync(ValidateCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string printerParcelName = userContext.PrinterParcelName;
            await UpdateProductWeightAsync(customerId, command.ProductCode, command.Weight, cancellationToken);
            await productSheetService.UpdateProductPackageCodeAsync(customerId, command.ProductCode, command.Packaging, false, cancellationToken);
            var printer = await printerService.GetPrinterByNameAsync(printerParcelName, cancellationToken);
            await printerService.ProductBarCodeAsync(printer!.Url, printer.Name, command.ProductCode, 1);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        private async Task UpdateProductWeightAsync(int customerId, string productCode, decimal weight, CancellationToken cancellationToken)
        {
            Product? product = await repository.GetQuery<Product>().Where(x=>x.CustomerId == customerId && x.ProductCode == productCode).FirstOrDefaultAsync(cancellationToken);
            if(product != null)
            {
                product.CalculatedWeight = weight;
                await repository.UpdateAsync<Product>(product, false, cancellationToken);
            }
        }
        private async Task<Order?> GetOrderInformationAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Order>()
                .Where(x=>x.CustomerId == customerId
                && x.OrderNumber == orderNumber)
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<bool> IsOrderPartialAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await (from ol in repository.GetQuery<OrderLine>()
                          join o in repository.GetQuery<Order>()
                          on new { ol.CustomerId, ol.OrderNumber } equals new { o.CustomerId, o.OrderNumber }
                          where ol.CustomerId == customerId && ol.OrderNumber == orderNumber && ol.InitialQuantity == ol.Quantity && o.LockCode == "1"
                          select new
                          {
                              ol.OrderNumber,
                              ol.CustomerId,
                              ol.ProductCode,
                              ol.ProductName,
                              ol.InitialQuantity,
                              ol.Quantity
                          }).Distinct().AnyAsync(cancellationToken);
        }
        private async Task<bool> OrderBlockedAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Order>()
                    .Where(o => o.CustomerId == customerId &&
                                o.OrderNumber == orderNumber)
                    .Select(o => o.LockCode)
                    .FirstOrDefaultAsync(cancellationToken) == "1";
        }
        private async Task<List<ProductResult>> GetOrderProductsAsync(int customerId, string orderNumber, string productCode, CancellationToken cancellationToken)
        {
            var sql = MonoProductSqlQueryBuilder.SQL_ORDER_PRODUCT_GET;
            var sqlParams = new List<MySqlParameter>
            {
                new(AppConsts.Conditionnement.CUSTOMER_ID, customerId),
                new(AppConsts.Conditionnement.ORDER_NUMBER, orderNumber)
            };
            var result = await repository.GetSqlQuery<ProductReadEFQueryResult>(sql, sqlParams.ToArray()).ToListAsync(cancellationToken);
            var filtered = new List<ProductResult>();

            foreach (var item in result)
            {
                bool addProduct = true;

                if ((!string.IsNullOrEmpty(productCode) && item.ProductCode != productCode) || 
                        (string.IsNullOrEmpty(productCode) && item.BoxPreparation == 0))
                {
                    addProduct = false;
                }

                if (!addProduct)
                    continue;

                var product = new ProductResult
                {
                    ProductCode = item.ProductCode,
                    ProductCodeExternal = item.ExternalCode,
                    BarCode = item.BarCode,
                    MultiBarCodes = item.MultiBarCodes,
                    Variants = item.Variants,
                    BarCodeInternal = item.BarCodeInternal,
                    ProductTypeCategory = item.CategoryTypeCode.ToString(CultureInfo.InvariantCulture),
                    Title = item.ProductName,
                    Model = item.Model,
                    Size = item.Size,
                    Color = item.Color,
                    MultiPack = item.MultiPack == 1,
                    SerialNumber = item.SerialNumber == 1,
                    Height = item.Height,
                    Length = item.Length,
                    Width = item.Width,
                    PackageCode = item.PackingTypeCode,
                    Weight = item.CalculatedWeight,
                    Quantity = string.IsNullOrEmpty(productCode) ? item.Quantity ??0 : 1
                };

                filtered.Add(product);
            }
            return filtered;
        }
        private async Task<List<ProductComponentResult>> GetComponentCodesAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            var productComponent = await repository.GetQuery<ProductComponent>()
                .Where(x=>x.CustomerId == customerId
                && x.ProductCode == productCode)
                .ToListAsync(cancellationToken);
            return productComponent.Adapt<List<ProductComponentResult>>();
        }
        private async Task<List<string>> GetProductSerialNumbersAsync(int customerId, string orderNumber, string productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderSerialNumber>()
                .Where(x=>x.CustomerId == customerId
                && x.OrderNumber == orderNumber
                && x.ProductCode == productCode)
                .Select(x=>x.SerialNumber)
                .ToListAsync(cancellationToken);
        }
        private async Task<List<ProductResult>> ManagePickingLotsForBurstAsync(Order order, List<ProductResult> products, CancellationToken cancellationToken)
        {
            var param = await globalCustomerService.GetParameterValueAsync(order.CustomerId, AppConsts.ExpeditionConst.CONTROLE_EXPEDITION_LOT, 
                cancellationToken, orderNature: order.OrderNature.ToString());

            if (param != "1")
                return products;

            List<ParcellingPickingLotEntity> pickingLots = await GetPickingLotAsync(order.CustomerId, order.OrderNumber, cancellationToken);
            foreach (var product in products)
            {
                var lotsForProduct = pickingLots
                    .Where(x => x.ProductCode == product.ProductCode)
                    .ToList();

                if (lotsForProduct.Count > 0)
                {
                    product.Pickinglots = lotsForProduct;
                }
            }
            return products;
        }
        private async Task<List<ParcellingPickingLotEntity>> GetPickingLotAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<PickingLot>()
                    .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                    .GroupBy(x => new { x.ProductCode, x.ProductLotCode })
                    .Select(g => new ParcellingPickingLotEntity
                    {
                        ProductCode = g.Key.ProductCode,
                        ProductLotCode = g.Key.ProductLotCode,
                        Quantity = g.Sum(x => x.Quantity)
                    })
                    .ToListAsync(cancellationToken);
        }
    }
}