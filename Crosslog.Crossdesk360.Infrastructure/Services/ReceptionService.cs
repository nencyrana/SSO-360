using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.GenerationEnsemble.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Application.Features.Reception.GenerateOrderingGroup;
using Crosslog.Crossdesk360.Application.Features.Reception.GetCommandeFournisseurList;
using Crosslog.Crossdesk360.Application.Features.Reception.GetMaxAndToleratedQuantity;
using Crosslog.Crossdesk360.Application.Features.Reception.GetNewGroupNumber;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange;
using Crosslog.Crossdesk360.Application.Features.Reception.HandleQuantityChange;
using Crosslog.Crossdesk360.Application.Features.Reception.UpdateCommandeFournisseurProduct;
using Crosslog.Crossdesk360.Application.Features.Reception.ValidateReception;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CarrierPlateform;
using Crosslog.Crossdesk360.Domain.Models.GlobalTools;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using static Crosslog.Crossdesk360.Domain.RequestModels.SupplierOrderRequests;
using static Crosslog.Crossdesk360.Domain.Results.ReceptionResults;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ReceptionService(IGlobalCustomerRepository repository,
        IToolsService toolsService,
        ISupplierArrivalService supplierArrivalService,
        ISupplierOrderService supplierOrderService,
        IUserContext userContext,
        IGlobalCustomerService globalCustomerService,
        IProductService productService,
        IReturnService returnService,
        IOrderingGroupService orderingGroupService,
        IPrinterService printerService,
        ICustomExceptionService customExceptionService,
        IParcelingService parcelingService) : IReceptionService
    {
        public async Task<List<string>> GenerateOrderingGroupAsync(GenerateOrderingGroupCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string username = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int? supplierArrivalRetailId = command!.SupplierArrivalRetailId;
            bool haveQuantity = false;

            int groupNumber = await toolsService.GetCounterAsync(null, null, "OrderingGroup", true, cancellationToken);
            List<string> groupNumberParcels = new List<string>();
            await repository.ExecuteInTransactionAsync(async () =>
            {
                Dictionary<string, OrderingGroupEntity> dicoOrderingGroupEntities = new Dictionary<string, OrderingGroupEntity>();

                DateTime? supplierArrivalRetailDate = null;
                if (supplierArrivalRetailId > 0)
                {
                    supplierArrivalRetailDate = await supplierArrivalService.GetSupplierArrivalRetailDateAsync(supplierArrivalRetailId.Value, cancellationToken);
                }

                foreach (string supplierOrderNumber in command.SupplierOrderNumbers)
                {
                    if (supplierArrivalRetailId > 0)
                    {
                        DateTime? supplierOrderArrivalDate = await supplierOrderService.GetSupplierOrderArrivalDateAsync(customerId, supplierOrderNumber, cancellationToken);

                        if (supplierOrderArrivalDate == null || supplierOrderArrivalDate.Value < supplierArrivalRetailDate!.Value)
                        {
                            await supplierOrderService.UpdateSupplierOrderArrivalDateAsync(customerId, supplierOrderNumber, supplierArrivalRetailDate!.Value, cancellationToken);
                        }
                    }

                    List<LigneCommandeFournisseurEntity> ligneCommandeFournisseurEntities = await supplierOrderService.GetSupplierOrderRetailAsync(customerId, supplierOrderNumber, cancellationToken);

                    foreach (LigneCommandeFournisseurEntity ligneCommandeFournisseurEntity in ligneCommandeFournisseurEntities)
                    {
                        if (ligneCommandeFournisseurEntity.Quantity > 0)
                        {
                            haveQuantity = true;

                            if (!dicoOrderingGroupEntities.TryGetValue(ligneCommandeFournisseurEntity.ProductCode, out OrderingGroupEntity? value))
                            {
                                OrderingGroupEntity orderingGroupEntity = new OrderingGroupEntity();

                                orderingGroupEntity.CustomerId = customerId;
                                orderingGroupEntity.ProductCode = ligneCommandeFournisseurEntity.ProductCode;
                                orderingGroupEntity.BarCode = ligneCommandeFournisseurEntity.ProductBarCode;
                                orderingGroupEntity.BarCodeInternal = ligneCommandeFournisseurEntity.ProductBarInternalCode;
                                orderingGroupEntity.ExternalCode = ligneCommandeFournisseurEntity.ProductExternalCode;
                                orderingGroupEntity.ProductLotCode = string.Empty;
                                orderingGroupEntity.CreatedDate = DateTime.Now;
                                orderingGroupEntity.ReceiptLogin = username;
                                orderingGroupEntity.ReceiptTime = DateTime.Now;
                                orderingGroupEntity.EventStock = "10";
                                orderingGroupEntity.EventSource = supplierOrderNumber;
                                orderingGroupEntity.GroupNumber = groupNumber;
                                orderingGroupEntity.SupplierArrivalRetailId = (int)supplierArrivalRetailId!;
                                orderingGroupEntity.SupplierArrivalRetailDate = supplierArrivalRetailDate;

                                dicoOrderingGroupEntities.Add(ligneCommandeFournisseurEntity.ProductCode, orderingGroupEntity);
                            }
                            else
                            {
                                value.EventSource += "," + supplierOrderNumber;
                            }

                            dicoOrderingGroupEntities[ligneCommandeFournisseurEntity.ProductCode].QuantityPicking += ligneCommandeFournisseurEntity.Quantity;

                            await supplierOrderService.ValidateSupplierOrderRetailQuantityAsync(customerId, supplierOrderNumber, ligneCommandeFournisseurEntity.ProductCode, 0, cancellationToken);
                            await productService.UpdateProductReceiptQuantityAsync(customerId, ligneCommandeFournisseurEntity.ProductCode, ligneCommandeFournisseurEntity.Quantity, cancellationToken);
                        }
                    }

                    await supplierOrderService.UpdateCommandeFournisseurStateAsync(customerId, supplierOrderNumber, "20", cancellationToken);
                    await supplierOrderService.UpdateCommandeFournisseurOrderingGroupNumberAsync(customerId, supplierOrderNumber, groupNumber, cancellationToken);

                    await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                    {
                        CustomerId = customerId,
                        OrderNumber = supplierOrderNumber,
                        EventCode = "20",
                        Login = username,
                        Comment = string.Empty,
                        OrderState = "20"
                    }, cancellationToken);
                }

                await CreateEnsemblesAsync(dicoOrderingGroupEntities.Values.ToList(),cancellationToken);

                if (!haveQuantity)
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoQtyRcvOnTheseSupplierOrders, cancellationToken);

                await orderingGroupService.UpdateOrderingGroupControlRequiredAsync(groupNumber, cancellationToken);

                for (int i = 0; i < command.ParcelCount; i++)
                {
                    int orderingGroupPackId = await orderingGroupService.CreateOrderingGroupPackAsync(groupNumber, cancellationToken);
                    groupNumberParcels.Add(groupNumber.ToString("000000", CultureInfo.InvariantCulture) + " " + orderingGroupPackId.ToString(CultureInfo.InvariantCulture));
                }
                PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterName, cancellationToken);
                if (!string.IsNullOrEmpty(printer?.Url))
                {
                    string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
                    foreach (string groupNumberParcel in groupNumberParcels)
                    {
                        await printerService.OrderingGroupAsync(printer.Url, command.PrinterName, groupNumberParcel, customerCode);
                    }
                }

            }, cancellationToken);
            return groupNumberParcels;
        }

        public async Task<GetCommandeFournisseurListResult> GetCommandeFournisseurListAsync(GetCommandeFournisseurListCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;

            GetCommandeFournisseurListResult result = new GetCommandeFournisseurListResult
            {
                Orders = await supplierOrderService.GetSupplierOrdersListAsync(customerId, command, cancellationToken)
            };

            if (result.Orders.Count == 1
                && result.Orders[0].State == "30"
                && command!.ProductsCodes.Count == 1
                && command.ArrivalId > 0)
            {
                string productCodeInternal = string.Empty;

                if (!string.IsNullOrEmpty(command.ProductsCodes[0]))
                {
                    productCodeInternal = await toolsService.GetProductCodeAsync(customerId, command.ProductsCodes[0], cancellationToken);
                }

                result.RetailLines = await supplierOrderService.GetSupplierOrdersRetailsAsync(customerId, productCodeInternal, "", result.Orders[0].Number, cancellationToken);
            }

            return result;
        }

        public async Task<string> HaveLockRecordAsync(string productCode, CancellationToken cancellationToken)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            Tuple<string, string> result = await toolsService.HaveLockRecordAsync(new HaveLockRecordRequest
            {
                CustomerId = userContext.CustomerId,
                Login = login,
                LockType = AppConsts.ReceptionConst.Reception,
                Identifiant = productCode,
                Delay = 120
            }, cancellationToken);
            return result.Item1;
        }

        public async Task<LigneCommandeFournisseurEntity> UpdateCommandeFournisseurProductAsync(UpdateCommandeFournisseurProductCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            LigneCommandeFournisseurEntity currentLigneCommandeFournisseur = command!.LigneCommandeFournisseur;
            IQueryable<int> quantityQuery = repository.GetQuery<SupplierOrderRetail>()
                .Where(x => x.CustomerId == customerId
                            && x.OrderNumber == currentLigneCommandeFournisseur.Number
                            && x.ProductCode == currentLigneCommandeFournisseur.ProductCode)
                .Select(x => x.CurrentQuantity);

            int currentQuantity = await quantityQuery.FirstOrDefaultAsync(cancellationToken);

            currentLigneCommandeFournisseur.CurrentQuantity = currentQuantity;

            var productQuery = repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId
                            && p.ProductCode == currentLigneCommandeFournisseur.ProductCode)
                .Select(p => new
                {
                    p.CalculatedWeight,
                    p.BarCodeInternal,
                    p.ReceiptQuantity,
                    p.ReceiptReserveQuantity
                });

            var productData = await productQuery.FirstOrDefaultAsync(cancellationToken);

            if (productData != null)
            {
                currentLigneCommandeFournisseur.ProductWeight = productData.CalculatedWeight;
                currentLigneCommandeFournisseur.ProductBarInternalCode = productData.BarCodeInternal ?? string.Empty;
                currentLigneCommandeFournisseur.ReceptionQuantity = productData.ReceiptQuantity;
                currentLigneCommandeFournisseur.ReceptionReserveQuantity = productData.ReceiptReserveQuantity;
            }

            return currentLigneCommandeFournisseur;
        }

        public async Task<string> GetMaxAndToleratedQuantityAsync(GetMaxAndToleratedQuantityQuery query, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            string toleranceTextValue = await globalCustomerService.GetParameterValueAsync(customerId, "tolerance_reception", cancellationToken);

            ReceptionToleranceResult tolerance = new ReceptionToleranceResult
            {
                CustomerId = customerId,
                CustomerCode = customerCode,
                ToleranceTextValue = toleranceTextValue
            };

            (tolerance.ToleranceType, tolerance.ToleranceValue) = await DetectToleranceTypeAsync(tolerance.CustomerCode, tolerance.ToleranceTextValue, cancellationToken);

            tolerance.ToleranceQuantity = ReceptionHelper.CalculateToleranceQuantity(tolerance.ToleranceType, tolerance.ToleranceValue, query.Ordered);
            int maxToleratedQuantity = ReceptionHelper.GetMaxToleratedQuantity(tolerance.ToleranceType, tolerance.ToleranceValue, query.Ordered);

            string maxTolerated;
            switch (tolerance.ToleranceType)
            {
                case ReceptionToleranceType.NoLimit:
                    maxTolerated = "illimité";
                    break;
                case ReceptionToleranceType.UnAuthorized:
                    maxTolerated = $"{query.Ordered - query.Current}(0)";
                    break;
                case ReceptionToleranceType.AuthorizedValue:
                    maxTolerated = $"{maxToleratedQuantity - query.Current}({tolerance.ToleranceValue})";
                    break;
                case ReceptionToleranceType.AuthorizedPercent:
                    maxTolerated = $"{maxToleratedQuantity - query.Current}({tolerance.ToleranceQuantity})";
                    break;
                default:
                    maxTolerated = string.Empty;
                    break;
            }

            return maxTolerated;
        }

        public async Task<string> GetProductAssortmentSectorAsync(GetProductAssortmentSectorQuery query, CancellationToken cancellationToken)
        {
            List<ProductAssortmentRetail> items = await repository.GetQuery<ProductAssortmentRetail>()
                .Where(x => x.ProductAssortmentId == query.ProductAssortmentId)
                .OrderByDescending(x => x.Quantity)
                .ToListAsync(cancellationToken);

            if (items.Count == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RangeConfigAndUseIsImpossible, cancellationToken);
            }

            ProductAssortmentRetail? matchedItem = items.FirstOrDefault(x => query.Quantity >= x.Quantity);

            string sector = matchedItem?.Sector ?? items.FirstOrDefault()!.Sector;

            return sector;
        }

        public async Task<ValidateReceptionResult> ValidateReceptionAsync(ValidateReceptionCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            LigneCommandeFournisseurEntity currentLigneCommandeFournisseur = command.CurrentLigneCommandeFournisseur;

            await repository.ExecuteInTransactionAsync(async () =>
            {
                await PrepareAndValidateReceptionAsync(command, currentLigneCommandeFournisseur, customerId, cancellationToken);
                await ProcessReceptionAsync(command, currentLigneCommandeFournisseur, customerId, cancellationToken);
            }, cancellationToken);

            PrinterAddressResult? printerAddressResult = await printerService.GetPrinterByNameAsync(command.PrinterName, CancellationToken.None);

            ValidateReceptionResult validateReceptionResult = new ValidateReceptionResult();
            if (!string.IsNullOrEmpty(printerAddressResult!.Url))
            {
                if (command.ParcelQuantity > 0)
                {
                    await printerService.ProductBarCodeAsync(printerAddressResult!.Url, command.PrinterName, currentLigneCommandeFournisseur.ProductCode, command.ParcelQuantity);
                }

                if (command.ParcelLotQuantity > 0)
                {
                    await printerService.ProductBarCodeAsync(printerAddressResult!.Url, command.PrinterName, currentLigneCommandeFournisseur.ProductLotCode, command.ParcelLotQuantity);
                }
            }
            else
            {
                if (command.ParcelQuantity > 0)
                {
                    validateReceptionResult.PrinterDirectOrder.Add("$RECEPTION|" + currentLigneCommandeFournisseur.ProductCode + "|" + command.ParcelQuantity.ToString(CultureInfo.InvariantCulture) + "||");
                }

                if (command.ParcelLotQuantity > 0)
                {
                    validateReceptionResult.PrinterDirectOrder.Add("$RECEPTION|" + command.LotCode + "|" + command.ParcelLotQuantity.ToString(CultureInfo.InvariantCulture));
                }
            }
            validateReceptionResult.Reconditioning = await IsProductReconditioningAsync(customerId, currentLigneCommandeFournisseur.ProductCode, cancellationToken);

            return validateReceptionResult;
        }

        public async Task<HandleLotChangeResult> HandleLotChangeAsync(HandleLotChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            ReadLotCodeResult lotDetails = await toolsService.ReadLotCodeAsync(customerId, command.Lot, command.Date, cancellationToken);

            if (!String.IsNullOrEmpty(command.ProductLotCode) && command.Lot != command.ProductLotCode)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.EnteredLotDoesNotCorrespondsToGrid, cancellationToken);
            }

            ProductLotResult productLot = await GetProductLotAsync(customerId, command.Number, command.ProductCode, command.Lot, cancellationToken);
            return new HandleLotChangeResult
            {
                LotCode = lotDetails.LotCode,
                LotDate = lotDetails.LotDate,
                ProductLot = productLot
            };
        }

        public async Task<HandleQuantityChangeResult> HandleQuantityChangeAsync(HandleQuantityChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            string stockCrossDocking = string.Empty;

            if (command.QuantityAvailable > 0)
            {
                await parcelingService.LockRecordAsync(new LockRecord
                {
                    CustomerId = customerId,
                    Login = login,
                    LockType = AppConsts.ReceptionConst.Reception,
                    Identifiant = command.ProductCode
                }, true, cancellationToken);

                if (command.QuantityAvailable >= command.CrossdockingQuantity)
                {
                    stockCrossDocking = command.CrossdockingQuantity.ToString(CultureInfo.InvariantCulture);
                    command.QuantityAvailable -= command.CrossdockingQuantity;
                }
                else
                {
                    stockCrossDocking = command.QuantityAvailable.ToString(CultureInfo.InvariantCulture);
                    command.QuantityAvailable = 0;
                }
            }
            else
            {
                stockCrossDocking = "0";
                if (await HaveCrossdockingAsync(command.Number, command.ProductCode, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RefToCrossDockingIsImpossible, cancellationToken);
                }
            }

            HandleQuantityChangeResult handleQuantityChangeResult = new HandleQuantityChangeResult
            {
                StockCrossDocking = stockCrossDocking
            };
            int stockCrossDockingQuantity = int.Parse(stockCrossDocking, CultureInfo.InvariantCulture);
            if (stockCrossDockingQuantity > 0)
            {
                int stockCrossdockingPure = await GetCrossdockingQuantityPureAsync(customerId, command.Number, command.ProductCode, cancellationToken);
                if (stockCrossdockingPure > stockCrossDockingQuantity)
                {
                    stockCrossdockingPure = stockCrossDockingQuantity;
                }
                handleQuantityChangeResult.StockCrossDockingPure = stockCrossdockingPure;
            }

            return handleQuantityChangeResult;
        }

        public async Task<string> GetNewGroupNumberAsync(GetNewGroupNumberCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            PrinterAddressResult? printer = await printerService.GetPrinterByNameAsync(command.PrinterName, cancellationToken);
            string printerUrl = printer?.Url ?? string.Empty;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            string groupNumber = await returnService.GetNewGroupNumberAsync(new ReturnRequests.GetNewGroupNumberRequest
            {
                CustomerId = customerId,
                ProductCode = command.ProductCode,
                PrinterName = command.PrinterName,
                PrinterUrl = printerUrl,
                LotCode = command.LotCode,
                Login = login,
                EventStock = command.EventStock,
                EventSource = command.EventSource,
                ProductVariantCode = command.ProductVariantCode
            },
            command.CurrentLigneCommandeFournisseur,
            cancellationToken);
            return groupNumber;
        }

        private async Task<int> GetCrossdockingQuantityPureAsync(int customerId, string supplyOrderNumber, string productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstDocking>()
                .CountAsync(bd =>
                    bd.CustomerId == customerId &&
                    bd.SupplyOrderNumber == supplyOrderNumber &&
                    bd.ProductCode == productCode &&
                    bd.State == 0 &&
                    bd.Stock == 0,
                    cancellationToken);
        }

        private async Task<bool> HaveCrossdockingAsync(string supplyOrderNumber, string productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstDocking>()
                .AnyAsync(bd =>
                    bd.SupplyOrderNumber == supplyOrderNumber &&
                    bd.ProductCode == productCode,
                    cancellationToken);
        }

        private async Task<ProductLotResult> GetProductLotAsync(int customerId, string orderNumber, string productCode, string productLotCode, CancellationToken cancellationToken)
        {
            SupplierOrderRetail? supplierOrderRetail = await repository.GetQuery<SupplierOrderRetail>()
                .Where(sor =>
                    sor.CustomerId == customerId &&
                    sor.OrderNumber == orderNumber &&
                    sor.ProductCode == productCode &&
                    sor.ProductLotCode == productLotCode)
                .FirstOrDefaultAsync(cancellationToken);

            ProductLotResult? productLot = await repository.GetQuery<ProductLot>()
                .Where(pl =>
                    pl.CustomerId == customerId &&
                    pl.ProductCode == productCode &&
                    pl.ProductLotCode == productLotCode)
                .Select(pl => new ProductLotResult
                {
                    ProductLotId = pl.ProductLotId,
                    ProductCode = pl.ProductCode!,
                    ProductLotCode = pl.ProductLotCode!,
                    ExpiredDate = pl.ExpiredDate,
                    CustomerId = pl.CustomerId
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (productLot == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SupplierOrderBatchNotExist, cancellationToken);
            }

            if (supplierOrderRetail != null)
            {
                productLot.Quantity = supplierOrderRetail.InitialQuantity - supplierOrderRetail.CurrentQuantity;
            }

            return productLot;
        }

        private async Task<(ReceptionToleranceType, double)> DetectToleranceTypeAsync(string customerCode, string toleranceTextValue, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(toleranceTextValue))
            {
                Dictionary<string, string> errorParams = new()
                {
                    { "{0}", customerCode },
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ToleranceReceptionParamIsEmpty, errorParams, cancellationToken);
            }

            if (toleranceTextValue.Contains("%"))
            {
                if (double.TryParse(toleranceTextValue.Replace("%", "").Trim(), out double percent))
                    return (ReceptionToleranceType.AuthorizedPercent, percent);
            }
            else if (int.TryParse(toleranceTextValue.Trim(), out int numeric))
            {
                switch (numeric)
                {
                    case -1:
                        return (ReceptionToleranceType.NoLimit, numeric);
                    case 0:
                        return (ReceptionToleranceType.UnAuthorized, numeric);
                    case > 0:
                        return (ReceptionToleranceType.AuthorizedValue, numeric);
                    default:
                        await ThrowNonValidAsync(customerCode, toleranceTextValue, cancellationToken);
                        break;
                }
            }

            await ThrowNonValidAsync(customerCode, toleranceTextValue, cancellationToken);
            return default;

        }

        private async Task ThrowNonValidAsync(string code, string value, CancellationToken cancellationToken)
        {
            Dictionary<string, string> errorParams = new()
            {
                { "{0}", value },
                { "{1}", code },
            };
            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ValueOfToleranceReceptionParamIsIncorrect, errorParams, cancellationToken);
        }

       

        private async Task UpdateProductAsync(int customerId, int quantityPicking, int quantityReserve, LigneCommandeFournisseurEntity currentLigneCommandeFournisseur, CancellationToken cancellationToken)
        {
            Product? product = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == currentLigneCommandeFournisseur.ProductCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                Dictionary<string, string> errorParams = new()
                {
                    { "{0}", customerId.ToString(CultureInfo.InvariantCulture) },
                    { "{1}", currentLigneCommandeFournisseur.ProductCode },
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFoundForCustomerAndProdCode, errorParams, cancellationToken);
            }

            product.CalculatedWeight = currentLigneCommandeFournisseur.ProductWeight;
            product.BarCodeInternal = currentLigneCommandeFournisseur.ProductBarInternalCode;

            product.ReceiptQuantity = (product.ReceiptQuantity > 0 ? product.ReceiptQuantity : 0) + quantityPicking;
            product.ReceiptReserveQuantity = (product.ReceiptReserveQuantity > 0 ? product.ReceiptReserveQuantity : 0) + quantityReserve;

            await repository.UpdateAsync(product, cancellationToken: cancellationToken);
        }

        private async Task<ProductLot?> GetItemProductLotAsync(int customerId, string productReference, string lotReference, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<ProductLot>()
                .Where(pl => pl.ProductCode == productReference
                          && pl.ProductLotCode == lotReference
                          && pl.CustomerId == customerId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task CreateProductLotAsync(CreateProductLotRequest request, CancellationToken cancellationToken)
        {
            ProductLot productLot = new ProductLot
            {
                ProductCode = request.ProductCode,
                ProductLotCode = request.LotReference,
                ExpiredDate = request.Date!.Value,
                CustomerId = request.CustomerId,
                ReceiptQuantity = request.QuantityPicking,
                ReceiptReserveQuantity = request.QuantityReserve,
                ReceiptRebutQuantity = request.QuantityRebut
            };

            await repository.AddAsync(productLot, cancellationToken: cancellationToken);
        }

        private async Task UpdateProductLotAsync(ProductLot productLot, int quantityPicking, int quantityReserve, int quantityRebut, CancellationToken cancellationToken)
        {
            productLot.ReceiptQuantity = (productLot.ReceiptQuantity > 0 ? productLot.ReceiptQuantity : 0) + quantityPicking;
            productLot.ReceiptReserveQuantity = (productLot.ReceiptReserveQuantity > 0 ? productLot.ReceiptReserveQuantity : 0) + quantityReserve;
            productLot.ReceiptRebutQuantity += quantityRebut;
            await repository.UpdateAsync(productLot, cancellationToken: cancellationToken);
        }

        private async Task<OrderingGroupEntity?> GetOrderingGroupAsync(int groupNumber, string productCode, int customerId, string? productLotCode, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<OrderingGroup>()
                .Where(og =>
                    og.GroupNumber == groupNumber &&
                    og.ProductCode == productCode &&
                    og.CustomerId == customerId &&
                    (og.ProductLotCode ?? string.Empty) == (productLotCode ?? string.Empty))
                .Select(og => new OrderingGroupEntity
                {
                    OrderingGroupId = og.OrderingGroupId,
                    CustomerId = og.CustomerId,
                    GroupNumber = og.GroupNumber,
                    ProductCode = og.ProductCode,
                    ProductVariantCode = og.ProductVariantCode ?? string.Empty,
                    LocationIdSource = og.LocationIdSource,
                    QuantityPicking = og.QuantityPicking,
                    QuantityReserve = og.QuantityReserve,
                    QuantityReserved = og.QuantityReserved,
                    QuantityRebut = og.QuantityRebut,
                    QuantityTransfert = og.QuantityTransfert,
                    EventSource = og.EventSource
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<bool> EnsembleHaveProductCodeForAnotherCustomerAsync(int groupNumber, OrderingGroupEntity orderingGroup,CancellationToken cancellationToken = default)
        {
            var codesToCheck = new[]
            {
                orderingGroup.ProductCode,
                orderingGroup.BarCode,
                orderingGroup.BarCodeInternal,
                orderingGroup.ExternalCode
            };

            int customerId = orderingGroup.CustomerId;

            return await repository.GetQuery<OrderingGroup>()
                .Where(og =>
                    og.GroupNumber == groupNumber &&
                    og.CustomerId != customerId &&
                    (
                        codesToCheck.Contains(og.ProductCode) ||
                        codesToCheck.Contains(og.ExternalCode) ||
                        codesToCheck.Contains(og.BarCode) ||
                        codesToCheck.Contains(og.BarCodeInternal)
                    ))
                .AnyAsync(cancellationToken);
        }

        private async Task<(bool IsTolerated, int MaxToleratedQuantity)> IsReceptionToleratedAsync(int customerId, int supplierOrderRetailQuantity, int receptionQuantity, int supplierOrderRetailCurrentQuantity, CancellationToken cancellationToken)
        {
            string customerCode = await returnService.GetCustomerCodeByIdAsync(customerId);
            string toleranceTextValue = await globalCustomerService.GetParameterValueAsync(customerId, "tolerance_reception", cancellationToken);

            ReceptionToleranceResult tolerance = new ReceptionToleranceResult
            {
                CustomerId = customerId,
                CustomerCode = customerCode,
                ToleranceTextValue = toleranceTextValue
            };
            (tolerance.ToleranceType, tolerance.ToleranceValue) = await DetectToleranceTypeAsync(tolerance.CustomerCode, tolerance.ToleranceTextValue, cancellationToken);

            int maxToleratedQuantity = ReceptionHelper.GetMaxToleratedQuantity(tolerance.ToleranceType, tolerance.ToleranceValue, supplierOrderRetailQuantity);
            bool isTolerated = ReceptionHelper.IsAuthorizedQuantity(supplierOrderRetailQuantity, receptionQuantity, supplierOrderRetailCurrentQuantity, maxToleratedQuantity, tolerance.ToleranceType);
            return (isTolerated, maxToleratedQuantity);
        }

        private async Task UpdateBurstDockingStateAsync(int customerId, string supplyOrderNumber, string productCode, int quantityCrossdocking, CancellationToken cancellationToken)
        {
            IQueryable<BurstDocking> query = repository.GetQuery<BurstDocking>()
              .Where(bd =>
                  bd.CustomerId == customerId &&
                  bd.SupplyOrderNumber == supplyOrderNumber &&
                  bd.ProductCode == productCode &&
                  bd.State == 0)
              .Take(quantityCrossdocking);

            await query.ExecuteUpdateAsync(setters => setters
                .SetProperty(bd => bd.State, 1),
                cancellationToken);
        }

        private async Task<bool> IsProductReconditioningAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Product>()
                .AnyAsync(p =>
                    p.CustomerId == customerId &&
                    p.ProductCode == productCode &&
                    p.Reconditioning == 1,
                    cancellationToken);
        }

        private async Task<int> GetProductQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .Select(p => p.Quantity)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task PrepareAndValidateReceptionAsync(ValidateReceptionCommand command, LigneCommandeFournisseurEntity currentLigneCommandeFournisseur, int customerId, CancellationToken cancellationToken)
        {
            command.ProductVariantCode = await globalCustomerService.GetParameterValueAsync(customerId, "MULTIPLE_VARIANTS_IN_LOCATION", cancellationToken) == "1" ? string.Empty : command.ProductVariantCode;
            string? productType = await toolsService.GetProductTypeAsync(customerId, currentLigneCommandeFournisseur.ProductCode, cancellationToken);
            if (productType != "P")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PossibleToRcvOnlyPhysicalProd, cancellationToken);
            }

            currentLigneCommandeFournisseur.ProductBarInternalCode = command.BarCodeInternal;
            currentLigneCommandeFournisseur.ProductWeight = command.Weight;

            List<SupplierOrderRetail> records = await repository.GetQuery<SupplierOrderRetail>()
                .Where(x => x.CustomerId == customerId
                            && x.OrderNumber == currentLigneCommandeFournisseur.Number
                            && x.ProductCode == currentLigneCommandeFournisseur.ProductCode)
                .ToListAsync(cancellationToken);

            SupplierOrderRetail? supplierorderretail = records.Count > 1
                ? records.FirstOrDefault(x => x.ProductLotCode == command.LotCode)
                : records.FirstOrDefault();

            currentLigneCommandeFournisseur.CurrentQuantity = supplierorderretail!.CurrentQuantity;
            currentLigneCommandeFournisseur.CurrentQuantity += command.QuantityPicking + command.QuantityReserve + command.QuantityCrossdocking;
            currentLigneCommandeFournisseur.CrossdockingQuantity -= command.QuantityCrossdocking;

            if (!command.DynamicCF && currentLigneCommandeFournisseur.CurrentQuantity > currentLigneCommandeFournisseur.Quantity)
            {
                (bool IsTolerated, int MaxToleratedQuantity) isToleratedResult = await IsReceptionToleratedAsync(customerId, currentLigneCommandeFournisseur.Quantity, currentLigneCommandeFournisseur.CurrentQuantity, 0, cancellationToken);
                if (!isToleratedResult.IsTolerated)
                {
                    Dictionary<string, string> errorParams = new()
                        {
                            { "{0}", (isToleratedResult.MaxToleratedQuantity - (currentLigneCommandeFournisseur.CurrentQuantity - command.QuantityPicking - command.QuantityReserve - command.QuantityCrossdocking)).ToString(CultureInfo.InvariantCulture) },
                        };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RemainingQtyToBeRcvPlsTryAgain, errorParams, cancellationToken);
                }
            }

            supplierorderretail.CurrentQuantity += command.QuantityPicking + command.QuantityReserve + command.QuantityCrossdocking;
            supplierorderretail.DockingQuantity -= command.QuantityCrossdocking;
            supplierorderretail.UpdatedDate = DateTime.Now;
            await repository.UpdateAsync(supplierorderretail, cancellationToken: cancellationToken);

            if (!string.IsNullOrEmpty(command.BarCodeInternal.Trim()))
            {
                string productCode = await toolsService.GetProductCodeAsync(customerId, command.BarCodeInternal, cancellationToken);

                if (!string.IsNullOrEmpty(productCode) && productCode != currentLigneCommandeFournisseur.ProductCode)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeExisrForAnotherProductPrintLbl, cancellationToken);
                }
            }
        }

        private async Task ProcessReceptionAsync(ValidateReceptionCommand command, LigneCommandeFournisseurEntity currentLigneCommandeFournisseur, int customerId, CancellationToken cancellationToken)
        {
            await UpdateProductAsync(customerId, command.QuantityPicking, command.QuantityReserve, currentLigneCommandeFournisseur, cancellationToken);

            if (command.DateLot != null)
            {
                ProductLot? productLot = await GetItemProductLotAsync(customerId, currentLigneCommandeFournisseur.ProductCode, command.LotCode, cancellationToken);

                if (productLot == null)
                {
                    await CreateProductLotAsync(new CreateProductLotRequest
                    {
                        ProductCode = currentLigneCommandeFournisseur.ProductCode,
                        LotReference = command.LotCode,
                        Date = command.DateLot,
                        CustomerId = customerId,
                        QuantityPicking = command.QuantityPicking,
                        QuantityReserve = command.QuantityReserve
                    }, cancellationToken);
                }
                else
                {
                    productLot.ExpiredDate = command.DateLot.Value;
                    await UpdateProductLotAsync(productLot, command.QuantityPicking, command.QuantityReserve, 0, cancellationToken);
                }
            }

            OrderingGroupEntity? orderingGroupPicking = null;
            OrderingGroupEntity? orderingGroupReserve = null;

            if (command.GroupNumberField > 0)
            {
                orderingGroupPicking = await GetOrderingGroupAsync(command.GroupNumberField, currentLigneCommandeFournisseur.ProductCode, customerId, command.LotCode, cancellationToken);
                if (orderingGroupPicking != null && orderingGroupPicking.ProductVariantCode != null && orderingGroupPicking.ProductVariantCode != command.ProductVariantCode)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotPossibleToMixDiffVariantsForSameStorage, cancellationToken);
                }
                if (orderingGroupPicking != null && orderingGroupPicking.EventSource != currentLigneCommandeFournisseur.Number)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotPossibleToMixIdentRefFromTwoSupplier, cancellationToken);
                }

                if (orderingGroupPicking != null && command.QuantityPicking > 0 && await EnsembleHaveProductCodeForAnotherCustomerAsync(command.GroupNumberField, orderingGroupPicking, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProdWithSameRefExistInPickingSetForAnotherCustomer, cancellationToken);
                }
            }

            if (command.GroupNumberReserveField > 0)
            {
                orderingGroupReserve = await GetOrderingGroupAsync(command.GroupNumberReserveField, currentLigneCommandeFournisseur.ProductCode, customerId, command.LotCode, cancellationToken);
                if (orderingGroupReserve != null && orderingGroupReserve.ProductVariantCode != null && orderingGroupReserve.ProductVariantCode != command.ProductVariantCode)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotPossibleToMixDiffVariantsForSameStorage, cancellationToken);
                }
                if (orderingGroupReserve != null && orderingGroupReserve.EventSource != currentLigneCommandeFournisseur.Number)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotPossibleToMixIdentRefFromTwoSupplier, cancellationToken);
                }

                if (orderingGroupReserve != null && command.QuantityReserve > 0 && await EnsembleHaveProductCodeForAnotherCustomerAsync(command.GroupNumberReserveField, orderingGroupReserve, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProdWithSameRefExistInSetReservedForAnotherCustomer, cancellationToken);
                }
            }

            if (command.QuantityPicking < 0 && (orderingGroupPicking == null || orderingGroupPicking.EventSource != currentLigneCommandeFournisseur.Number))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CFRegulationIsImpossiblePickingStgIsIncorrect, cancellationToken);
            }

            if (command.QuantityReserve < 0 && (orderingGroupReserve == null || orderingGroupPicking!.EventSource != currentLigneCommandeFournisseur.Number))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CFRegulationIsImpossibleReserveStgIsIncorrect, cancellationToken);
            }
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            DateTime? supplierArrivalRetailDate = await supplierArrivalService.GetSupplierArrivalRetailDateAsync(command.SupplierArrivalRetailId, cancellationToken);

            if (!await supplierOrderService.SupplierOrderIsInitializedAsync(customerId, currentLigneCommandeFournisseur.Number, cancellationToken))
            {
                await supplierOrderService.UpdateCommandeFournisseurStateAsync(customerId, currentLigneCommandeFournisseur.Number, "20", cancellationToken);
                await supplierOrderService.CreateSupplierOrderEventAsync(new SupplierOrderEventRequest
                {
                    CustomerId = customerId,
                    OrderNumber = currentLigneCommandeFournisseur.Number,
                    EventCode = "20",
                    Login = login,
                    Comment = string.Empty,
                    OrderState = "20"
                }, cancellationToken);

                if (command.SupplierArrivalRetailId > 0)
                {
                    DateTime? supplierOrderArrivalDate = await supplierOrderService.GetSupplierOrderArrivalDateAsync(customerId, currentLigneCommandeFournisseur.Number, cancellationToken);

                    if (supplierOrderArrivalDate == null || supplierOrderArrivalDate.Value < supplierArrivalRetailDate.Value)
                        await supplierOrderService.UpdateSupplierOrderArrivalDateAsync(customerId, currentLigneCommandeFournisseur.Number, supplierArrivalRetailDate.Value, cancellationToken);
                }
            }

            if (orderingGroupPicking == null)
            {
                if (command.QuantityPicking > 0)
                {
                    orderingGroupPicking = new OrderingGroupEntity()
                    {
                        CustomerId = customerId,
                        GroupNumber = command.GroupNumberField,
                        ProductCode = currentLigneCommandeFournisseur.ProductCode,
                        BarCode = currentLigneCommandeFournisseur.ProductBarCode,
                        BarCodeInternal = command.BarCodeInternal,
                        ExternalCode = currentLigneCommandeFournisseur.ProductExternalCode,
                        EventStock = "10",
                        EventSource = currentLigneCommandeFournisseur.Number,
                        QuantityPicking = command.QuantityPicking,
                        ProductLotCode = command.LotCode,
                        ProductVariantCode = command.ProductVariantCode,
                        CreatedDate = DateTime.Now,
                        ReceiptTime = DateTime.Now,
                        ReceiptLogin = login,
                        SupplierArrivalRetailId = command.SupplierArrivalRetailId,
                        SupplierArrivalRetailDate = supplierArrivalRetailDate,
                        Sector = command.Sector
                    };
                    await returnService.CreateEnsembleAsync(orderingGroupPicking, cancellationToken);
                }
            }
            else
            {
                orderingGroupPicking.QuantityPicking += command.QuantityPicking;
                orderingGroupPicking.BarCodeInternal = command.BarCodeInternal;
                orderingGroupPicking.SupplierArrivalRetailId = command.SupplierArrivalRetailId;
                orderingGroupPicking.SupplierArrivalRetailDate = supplierArrivalRetailDate;
                orderingGroupPicking.Sector = command.Sector;
                await returnService.UpdateEnsembleAsync(orderingGroupPicking, cancellationToken);
            }

            if (orderingGroupReserve == null)
            {
                if (command.QuantityReserve > 0)
                {
                    orderingGroupReserve = new OrderingGroupEntity()
                    {
                        CustomerId = customerId,
                        GroupNumber = command.GroupNumberReserveField,
                        ProductCode = currentLigneCommandeFournisseur.ProductCode,
                        BarCode = currentLigneCommandeFournisseur.ProductBarCode,
                        BarCodeInternal = command.BarCodeInternal,
                        ExternalCode = currentLigneCommandeFournisseur.ProductExternalCode,
                        EventStock = "10",
                        EventSource = currentLigneCommandeFournisseur.Number,
                        QuantityReserve = command.QuantityReserve,
                        ProductLotCode = command.LotCode,
                        ProductVariantCode = command.ProductVariantCode,
                        CreatedDate = DateTime.Now,
                        ReceiptTime = DateTime.Now,
                        ReceiptLogin = login,
                        SupplierArrivalRetailId = command.SupplierArrivalRetailId,
                        SupplierArrivalRetailDate = supplierArrivalRetailDate
                    };
                    await returnService.CreateEnsembleAsync(orderingGroupReserve, cancellationToken);
                }
            }
            else
            {
                orderingGroupReserve.QuantityReserve += command.QuantityReserve;
                orderingGroupReserve.BarCodeInternal = command.BarCodeInternal;
                orderingGroupPicking!.SupplierArrivalRetailId = command.SupplierArrivalRetailId;
                orderingGroupPicking.SupplierArrivalRetailDate = supplierArrivalRetailDate;
                await returnService.UpdateEnsembleAsync(orderingGroupReserve, cancellationToken);
            }

            if (orderingGroupPicking!.QuantityPicking < 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ThisGeneratesNegvQtyOnPickingStg, cancellationToken);
            
            if (orderingGroupReserve!.QuantityReserve < 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ThisGeneratesNegvQtyOnReservedStg, cancellationToken);
            
            if (command.QuantityCrossdocking > 0)
                await UpdateBurstDockingStateAsync(customerId, currentLigneCommandeFournisseur.Number, currentLigneCommandeFournisseur.ProductCode, command.QuantityCrossdocking, cancellationToken);
            
            int quantity = await GetProductQuantityAsync(customerId, currentLigneCommandeFournisseur.ProductCode, cancellationToken);
            int totalMovement = command.QuantityPicking + command.QuantityReserve + command.QuantityCrossdocking;
            if (totalMovement != 0)
            {
                StockEvent stockEvent = new StockEvent
                {
                    MovementCode = totalMovement > 0 ? "9" : "7",
                    MovementId = currentLigneCommandeFournisseur.Number,
                    ProductCode = currentLigneCommandeFournisseur.ProductCode,
                    QuantityStock = quantity,
                    QuantityMovement = totalMovement > 0 ? totalMovement : Math.Abs(totalMovement),
                    Comment = string.Empty,
                    Login = login,
                    LocationNumber = string.Empty,
                    LocationNumberTarget = string.Empty,
                    CustomerId = customerId,
                    SupplierArrivalRetailId = string.Empty,
                    QuantityVariant = 1,
                    SupplierArrivalRetailDate = null,
                    Date = DateTime.Today,
                    Time = DateTime.Now.TimeOfDay,
                };
                await repository.AddAsync(stockEvent, cancellationToken: cancellationToken);
            }

            if (command.ParcelQuantity > 0)
            {
                StockEvent stockEvent = new StockEvent
                {
                    MovementCode = "8",
                    MovementId = currentLigneCommandeFournisseur.Number,
                    ProductCode = currentLigneCommandeFournisseur.ProductCode,
                    QuantityStock = quantity,
                    QuantityMovement = command.ParcelQuantity,
                    Comment = string.Empty,
                    Login = login,
                    LocationNumber = string.Empty,
                    LocationNumberTarget = string.Empty,
                    CustomerId = customerId,
                    SupplierArrivalRetailId = string.Empty,
                    QuantityVariant = 1,
                    SupplierArrivalRetailDate = null,
                    Date = DateTime.Today,
                    Time = DateTime.Now.TimeOfDay,
                };
                await repository.AddAsync(stockEvent, cancellationToken: cancellationToken);
            }
        }
        private async Task CreateEnsemblesAsync(
                    List<OrderingGroupEntity> orderingGroupEntities,
                    CancellationToken cancellationToken,
                    bool saveChanges = true)
        {
            if (orderingGroupEntities == null || orderingGroupEntities.Count == 0)
                return;

            var orderingGroups = orderingGroupEntities.Select(entity => new OrderingGroup
            {
                CustomerId = entity.CustomerId,
                GroupNumber = entity.GroupNumber,
                ProductCode = entity.ProductCode,
                BarCode = entity.BarCode,
                BarCodeInternal = entity.BarCodeInternal,
                ExternalCode = entity.ExternalCode,
                QuantityPicking = entity.QuantityPicking,
                QuantityReserve = entity.QuantityReserve,
                QuantityRebut = entity.QuantityRebut,
                QuantityTransfert = entity.QuantityTransfert,
                ProductLotCode = entity.ProductLotCode,
                ProductVariantCode = entity.ProductVariantCode,
                CreatedDate = entity.CreatedDate,
                ReceiptTime = entity.ReceiptTime,
                ReceiptLogin = entity.ReceiptLogin,
                EventStock = entity.EventStock,
                EventSource = entity.EventSource,
                Login = entity.Login,
                SupplierArrivalRetailId = entity.SupplierArrivalRetailId,
                SupplierArrivalRetailDate = entity.SupplierArrivalRetailDate,
                Sector = entity.Sector,
                LocationIdSource = entity.LocationIdSource,
                QuantityReserved = entity.QuantityReserved
            }).ToList();

            await repository.AddRangeAsync(orderingGroups, saveChanges, cancellationToken);
        }

    }
}
