using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductSheetDDL;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementCibleTextChanged;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementSourceTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLotTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleProductTextChange;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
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
using Mapsy;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using ProductEntity = Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results.ProductEntity;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ProductSheetService(IGlobalCustomerRepository repository, IReturnService returnService, ICacheService cacheService, IToolsService toolsService, IUserContext userContext,
        ICustomExceptionService customExceptionService, IGlobalCustomerService globalCustomerService, IOrderManagementService orderManagementService,
        IMailService mailService, IQuickAccessService quickAccessService, IOrderService orderService, IPreparationService preparationService,IProductService productService,IProductCategoriesService productCategoriesService,
        ILocalizationService localizationService) : IProductSheetService
    {
        public async Task<List<StockVerificationResult>> GetStockVerificationListfromCacheAsync(int groupNumber , CancellationToken ctx = default)
        {
            List<string> Roles = userContext.UserRoles;
            bool constainsRole =Roles.Contains(AppConsts.Roles.WarehouseTeamLeader);

            List<StockVerificationResult> cacheRecords = await cacheService.GetOrDefaultAsync<List<StockVerificationResult>>("stockVerificationlist",ctx) ?? [];

            if(cacheRecords.Any(x => x.GroupNumber == groupNumber))
            {
                return cacheRecords.Where(x => x.GroupNumber == groupNumber).ToList();
            }

            List<StockVerificationResult> fetchedRecords = await GetVerificationRetailAsync(groupNumber, constainsRole, ctx);
            cacheRecords.AddRange(fetchedRecords);
            await cacheService.SetAsync("stockVerificationlist", cacheRecords, TimeSpan.FromHours(1),ctx);
            return fetchedRecords;
        }

        public async Task<ProductSheetDDLResponse> ProductSheetDDLAsync(CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            ProductSheetDDLResponse response = new ProductSheetDDLResponse
            {
                ddlEmplacement = await GetLocationsAsync(cancellationToken),
                ddlTypeFacturation = await productCategoriesService.GetProductBillingTypesAsync(cancellationToken),
                ddlProductAssortment = await productCategoriesService.GetProductAssortmentAsync(cancellationToken),
                ddlSectorPicking = await GetCustomerSectorAsync(customerId, cancellationToken)
            };
            return response;
        }
        
        public async Task<ProductTextChangeResponse> handleProductTextChangeAsync(string productCode, bool historique, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            ProductResult productResult;
            var ProductCode = await toolsService.ReadProductCodeAsync(customerId, productCode, cancellationToken);
            productResult = await GetProductRetailAsync(customerId, productCode, historique, cancellationToken);
            productResult.ProductCode = ProductCode;
            string groupNumber = await GetVerificationGroupForProductAsync(productCode, cancellationToken);
            bool isVerificationOpen = string.IsNullOrEmpty(groupNumber);

            return new ProductTextChangeResponse
            {
                ProductResult = productResult ?? new ProductResult(),
                IsVerificationOpen = isVerificationOpen
            };
        }
        
        public async Task<EmplacementTextChangeResponse> HandleEmplacementTextChangeAsync(string locationText, string productCode, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string locationResult = string.Empty;
            if (locationText.Length < 12)
            {
                locationResult = await GetLocationBaseAsync(customerId, locationText, productCode, false, true, cancellationToken);
            }
            locationResult = string.IsNullOrEmpty(locationResult) ? locationText : locationResult;
            LocationMobileResult locationMobileResult = await GetLocationRetailForProductCodeAsync(customerId, productCode, locationResult, cancellationToken);
            return new EmplacementTextChangeResponse
            {
                location = locationResult ,
                quantity = locationMobileResult.Quantity
            };

        }

        public async Task<int> AddQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            LocationMobileResult? locationMobileResult = await GetLocationRetailAsync(customerId, location, cancellationToken);
            if (locationMobileResult == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotExistOrNotAssignedToClient, cancellationToken);
            }
            if (locationMobileResult.Type == "R")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationIsScrapType, cancellationToken);
            }

            ProductResult productEntity = await GetProductRetailAsync(customerId, productCode, false, cancellationToken);
            int locationQuantity = await GetLocationQuantityAsync(customerId, location, cancellationToken);
            int locationQuantityReserved = await GetLocationQuantityReservedAsync(customerId, location, cancellationToken);
            string? productLotCode = await GetProductLotCodeForLocationAsync(customerId, location, cancellationToken);
            if (quantity > locationQuantity - locationQuantityReserved)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ScrapNotAllowedInsufficientQuantity, cancellationToken);
            }
            return await repository.ExecuteInTransactionAsync<int>(async () =>
            {
                OrderingGroupEntity orderingGroupEntity = new OrderingGroupEntity
                {
                    CustomerId = customerId,
                    GroupNumber = await toolsService.GetCounterAsync(null, null, "OrderingGroup", true, cancellationToken),
                    ProductCode = productEntity.ProductCode!,
                    BarCode = productEntity.BarCode!,
                    BarCodeInternal = productEntity.BarCodeInternal!,
                    ExternalCode = productEntity.ProductCodeExternal!,
                    QuantityPicking = 0,
                    QuantityReserve = 0,
                    QuantityRebut = quantity,
                    ProductLotCode = productLotCode ?? string.Empty,
                    CreatedDate = DateTime.Now,
                    ReceiptLogin = login,
                    ReceiptTime = DateTime.Now,
                    EventStock = "21",
                    EventSource = string.Empty,
                };
                await orderManagementService.CreateEnsembleAsync(orderingGroupEntity, cancellationToken);
                locationQuantity = await RetrieveLocationQuantityAsync(customerId, location, quantity, cancellationToken);
                if (locationQuantity < 1)
                {
                    await OpenFreeLocationAsync(customerId, location, cancellationToken);
                }
                await RemoveQuantityStockProductAsync(customerId, productCode, quantity, cancellationToken);
                await returnService.UpdateProductQuantityReceiptAsync(customerId, productCode, 0, 0, quantity, 0, cancellationToken);
                if (!String.IsNullOrEmpty(productLotCode))
                {
                    await returnService.UpdateProductLotQuantityReceiptAsync(productCode, productLotCode, customerId, 0, 0, quantity, 0, cancellationToken);
                }

                return orderingGroupEntity.GroupNumber;
            }, cancellationToken);
        }
        public async Task<int> RemoveQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            LocationMobileResult? locationMobileResult = await GetLocationRetailAsync(customerId, location, cancellationToken);
            if (locationMobileResult == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotFound, cancellationToken);
            }
            if (locationMobileResult.Type != "R")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotScrapType, cancellationToken);
            }
            ProductResult productEntity = await GetProductRetailAsync(customerId, productCode, false, cancellationToken);
            int locationQuantity = await GetLocationQuantityAsync(customerId, location, cancellationToken);
            int locationQuantityReserved = await GetLocationQuantityReservedAsync(customerId, location, cancellationToken);
            if (quantity > locationQuantity - locationQuantityReserved)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.WithdrawQuantityExceedsAvailable, cancellationToken);
            }
            return await repository.ExecuteInTransactionAsync<int>(async () =>
            {
                OrderingGroupEntity orderingGroupEntity = new OrderingGroupEntity
                {
                    CustomerId = customerId,
                    GroupNumber = await toolsService.GetCounterAsync(null, customerId, "OrderingGroup", true, cancellationToken),
                    ProductCode = productEntity.ProductCode!,
                    BarCode = productEntity.BarCode!,
                    BarCodeInternal = productEntity.BarCodeInternal!,
                    ExternalCode = productEntity.ProductCodeExternal!,
                    QuantityPicking = 0,
                    QuantityReserve = 0,
                    QuantityRebut = -quantity,
                    ProductLotCode = locationMobileResult!.ProductLotCode!,
                    CreatedDate = DateTime.Now,
                    ReceiptLogin = login,
                    ReceiptTime = DateTime.Now,
                    EventStock = "22",
                    EventSource = string.Empty,
                };
                await orderManagementService.CreateEnsembleAsync(orderingGroupEntity, cancellationToken);
                await RetrieveLocationQuantityAsync(customerId, location, -quantity, cancellationToken);
                if (locationQuantity < 1)
                {
                    await OpenFreeLocationAsync(customerId, location, cancellationToken);
                }
                await RemoveQuantiteRebusDBAsync(customerId, productCode, quantity, cancellationToken);
                await returnService.UpdateProductQuantityReceiptAsync(customerId, productCode, 0, 0, quantity, 0, cancellationToken);
                if (!String.IsNullOrEmpty(locationMobileResult.ProductLotCode))
                {
                    await returnService.UpdateProductLotQuantityReceiptAsync(productCode, locationMobileResult.ProductLotCode, customerId, 0, 0, quantity, 0, cancellationToken);
                }
                return orderingGroupEntity.GroupNumber;
            }, cancellationToken);
        }
        public async Task DestructQuantiteRebusAsync(string productCode, string location, int quantity, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            LocationMobileResult? locationMobileResult = await GetLocationRetailAsync(customerId, location, cancellationToken);
            if (locationMobileResult == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotExistOrNotAssignedToClient, cancellationToken);
            }
            if (locationMobileResult.Type != "R")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationIsScrapType, cancellationToken);
            }
            ProductResult productEntity = await GetProductRetailAsync(customerId, productCode, false, cancellationToken);
            int locationQuantity = await GetLocationQuantityAsync(customerId, location, cancellationToken);
            int locationQuantityReserved = await GetLocationQuantityReservedAsync(customerId, location, cancellationToken);
            if (quantity > locationQuantity - locationQuantityReserved)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ScrapNotAllowedInsufficientQuantity, cancellationToken);
            }

            await repository.ExecuteInTransactionAsync(async () =>
            {
                locationQuantity = await RetrieveLocationQuantityAsync(customerId, location, quantity, cancellationToken);
                if (locationQuantity < 1)
                {
                    await OpenFreeLocationAsync(customerId, location, cancellationToken);
                }
                await RemoveQuantiteRebusDBAsync(customerId, productCode, quantity, cancellationToken);
                int quantityStock = await GetProductQuantityAsync(customerId, productCode, cancellationToken);
                StockEvent stockEvent = new StockEvent
                {
                    CustomerId = customerId,
                    ProductCode = productEntity.ProductCode,
                    MovementCode = "27",
                    Date = DateTime.Today,
                    Time = DateTime.Now.TimeOfDay,
                    Login = login,
                    QuantityStock = quantityStock,
                    QuantityMovement = quantity,
                    Comment = string.Empty,
                    LocationNumber = location,
                    LocationNumberTarget = string.Empty,
                    MovementId = string.Empty,
                    SupplierArrivalRetailId = string.Empty,
                    QuantityVariant = 1,
                    SupplierArrivalRetailDate = null
                };
                await repository.AddAsync(stockEvent, cancellationToken: cancellationToken);
            }, cancellationToken);
        }
        public async Task<HandleEmplacementSourceTextChangeResponse> HandleEmplacementSourceTextChangeAsync(string locationText, string productCode, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            LocationMobileResult locationMobileResult = await GetLocationRetailForProductCodeAsync(customerId, productCode, locationText, cancellationToken);
            if (locationMobileResult.Type == "R")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ScrapLocationTransferNotAllowed, cancellationToken);
            }
            List<ProductVariantResult> listProductVariantResults = await productCategoriesService.GetProductVariantAsync(productCode, cancellationToken);
            ProductVariantResult? productVariantResultlocation = new ProductVariantResult();
            ProductVariantResult productVariantResult = new ProductVariantResult()
            {
                ProductVariantId = 0,
                Label = await localizationService.GetLocalizationLabelValueAsync("TRANSFERPRODUCT.CONSUMPTION_UNIT", cancellationToken),
                Quantity = 1
            };
            listProductVariantResults.Add(productVariantResult);
            if (locationMobileResult.ProductVariantId > 0)
            {
                productVariantResultlocation = await GetProductVariantRetailAsync(locationMobileResult.ProductVariantId, cancellationToken);
            }
            return new HandleEmplacementSourceTextChangeResponse()
            {
                locationMobileResult = locationMobileResult,
                listProductVariantResult = listProductVariantResults,
                productVariantResultlocation = productVariantResultlocation
            };
        }
        
        public async Task<HandleEmplacementCibleTextChangedResponse> HandleEmplacementCibleTextChanged(HandleEmplacementCibleTextChangedCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            if (!string.IsNullOrWhiteSpace(command!.SourceLocation) && !string.IsNullOrWhiteSpace(command.TargetLocation))
            {
                if (command.TargetLocation.Trim().Length < 12)
                {
                    string freeLocation = await GetLocationBaseAsync(customerId, command.TargetLocation.Trim(), command.ProductCode, true, false, cancellationToken);

                    return new HandleEmplacementCibleTextChangedResponse { freeLocation = freeLocation };
                }
                else
                {
                    string? variantCibleText = string.Empty;
                    if (command.ProductVariantCibleText != null)
                    {
                        variantCibleText = command.ProductVariantCibleText;
                    }

                    var qtyCible = int.TryParse(command.TargetQuantity, NumberStyles.Integer, CultureInfo.InvariantCulture,
                        out var parsed) ? parsed : 0;

                    int state = await TransfertAsync(
                        command.ProductCode,
                        command.SourceLocation,
                        command.TargetLocation,
                        qtyCible,
                        command.ProductVariantCibleId,
                        command.VariantAction == "1",
                        command.ProductVariantSource != variantCibleText,
                        cancellationToken);
                    return new HandleEmplacementCibleTextChangedResponse { state = state };
                }
            }
            return new HandleEmplacementCibleTextChangedResponse { freeLocation = string.Empty, state = null };
        }
        
        public async Task<string> GetVerificationGroupForProductAsync(string productCode, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            return await repository.GetQuery<StockVerification>()
                .Where(sv => sv.CustomerId == customerId
                          && sv.ProductCode == productCode
                          && sv.State != 2)
                .OrderBy(sv => sv.GroupNumber)
                .Select(sv => sv.GroupNumber.ToString(CultureInfo.InvariantCulture))
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }
        
        public async Task<ProductCodeTextChangeProductVerifyResponse> ProductCodeTextChangeProductVerifyAsync(string productCode, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string productCodeText = await toolsService.ReadProductCodeAsync(customerId, productCode, cancellationToken);
            ProductEntity? productEntity = await returnService.ToolsGetProductRetailAsync(customerId, productCode, cancellationToken);
            if (productEntity == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductCodeUnknown, cancellationToken);
            }
            List<ProductVariantResult> listProductVariantResults = await productCategoriesService.GetProductVariantAsync(productCode, cancellationToken);
            if (listProductVariantResults.Count > 0)
            {
                ProductVariantResult productVariantResult = new ProductVariantResult();
                productVariantResult.ProductVariantId = 0;
                productVariantResult.Label = await localizationService.GetLocalizationLabelValueAsync("TRANSFERPRODUCT.CONSUMPTION_UNIT", cancellationToken);
                productVariantResult.Quantity = 1;
                listProductVariantResults.Add(productVariantResult);
            }
            return new ProductCodeTextChangeProductVerifyResponse
            {
                ProductCode = productCodeText,
                HaveLot = productEntity.HaveLot,
                listProductVariantEnities = listProductVariantResults
            };
        }
        
        public async Task<List<StockVerificationResult>> GetStockVerificationListAsync(int groupNumber, CancellationToken cancellationToken=default )
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            var stockVerifications = await GetStockVerificationListfromCacheAsync(groupNumber, cancellationToken);
            await UpdateStateStockVerificationAsync(groupNumber, 1, login, cancellationToken);
            var filteredResults = stockVerifications
                .Where(sv => sv.LocationId > 0)
                .ToList();

            return filteredResults;
        }
        
        public async Task<List<StockVerificationResult>> IsProductOpenAsync(int groupNumber, CancellationToken cancellationToken)
        {
            List<StockVerificationResult> stockVerifications = await GetStockVerificationListfromCacheAsync(groupNumber, cancellationToken);
            return stockVerifications;
        }
        
        public async Task<List<StockVerificationResult>> ValidateProductVerification(List<StockVerificationResult> stockVerificationResult, string productCodeText, string LocationText, int quantityVariant,
            int productVariantId, int quantityText, string lotText, string dateText, CancellationToken cancellationToken=default)
        {
            bool locationFound = false;
            CustomerInfoResult? CurrentUserEntity = await globalCustomerService.GetCustomerByIdAsync(userContext.CustomerId, cancellationToken);
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int customerId = userContext.CustomerId;

            if (!string.IsNullOrWhiteSpace(productCodeText) && !string.IsNullOrEmpty(LocationText) && quantityText != null)
            {
                var location = await GetLocationByCodeAsync(LocationText, cancellationToken);
                if (location == null || quantityText < location.ReservedQuantity)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationReservedForPreparations, cancellationToken);

                }
                string productCode = await toolsService.GetProductCodeAsync(customerId, productCodeText, cancellationToken);
                stockVerificationResult ??= new List<StockVerificationResult>();
                foreach (StockVerificationResult stockVerificationEntity in stockVerificationResult)
                {
                    if (stockVerificationEntity.Location == LocationText.Trim())
                    {
                        locationFound = true;
                        stockVerificationEntity.Login = login;

                        if (new[]
                        {
                            stockVerificationEntity.ProductCode,
                            stockVerificationEntity.ExternalCode,
                            stockVerificationEntity.BarCode,
                            stockVerificationEntity.BarCodeInternal
                        }
                        .Any(code => string.Equals(code, productCode)))
                        {
                            stockVerificationEntity.QuantityReal = quantityText * quantityVariant;
                            stockVerificationEntity.Quantity = await LocationVerifiedAsync(stockVerificationEntity, true, lotText, dateText, productVariantId, cancellationToken);
                        }
                        else
                        {
                            stockVerificationEntity.QuantityReal = 0;
                            stockVerificationEntity.Quantity = await LocationVerifiedAsync(stockVerificationEntity, true, lotText, dateText, productVariantId, cancellationToken);
                        }
                        break;
                    }
                }
                if (!locationFound && (productCode.ToUpper() == stockVerificationResult[0].ProductCode.ToUpper() || productCode.ToUpper() == stockVerificationResult[0].BarCode.ToUpper() || productCode.ToUpper() == stockVerificationResult[0].BarCodeInternal.ToUpper() || productCode.ToUpper() == stockVerificationResult[0].ExternalCode.ToUpper()))
                {
                    StockVerificationResult stockVerificationEntity = new StockVerificationResult();
                    stockVerificationEntity.CreatedDate = stockVerificationResult[0].CreatedDate;
                    stockVerificationEntity.CustomerId = stockVerificationResult[0].CustomerId;
                    stockVerificationEntity.GroupNumber = stockVerificationResult[0].GroupNumber;
                    stockVerificationEntity.Location = LocationText;
                    stockVerificationEntity.Login = login;
                    stockVerificationEntity.ProductCode = productCodeText;
                    stockVerificationEntity.QuantityReal = quantityText * quantityVariant;
                    stockVerificationEntity.State = 1;
                    stockVerificationEntity.Type = stockVerificationResult[0].Type;

                    stockVerificationEntity = await createStockVerificationAsync(CurrentUserEntity.WarehouseId, stockVerificationEntity, login, 1320, cancellationToken);
                    await UpdateStateStockVerificationAsync(stockVerificationEntity.GroupNumber, 1, login, cancellationToken);
                    stockVerificationEntity.Quantity = await LocationVerifiedAsync(stockVerificationEntity, false, lotText, dateText, productVariantId, cancellationToken);

                    List<StockVerificationResult> listStockVerificationEntities = new List<StockVerificationResult>(stockVerificationResult);
                    listStockVerificationEntities.Add(stockVerificationEntity);
                }
                return stockVerificationResult;
            }
            return stockVerificationResult;
        }

        public async Task TerminateSortingVerificationAsync(int groupNumber, string comment, CancellationToken cancellationToken = default)
        {
                bool chefEquipe = userContext.UserRoles.Any(role => new[] { AppConsts.Roles.WarehouseTeamLeader , AppConsts.Roles.Referent }.Contains(role));
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                string productCode = string.Empty;
                int customerId = 0;
                var stockVerificationResults = await GetStockVerificationListfromCacheAsync(groupNumber, cancellationToken);
                if (stockVerificationResults != null && stockVerificationResults.Count > 0)
                {
                    productCode = stockVerificationResults[0].ProductCode;
                    customerId = stockVerificationResults[0].CustomerId;
                }
                foreach (StockVerificationResult stockVerificationEntity in stockVerificationResults)
                {
                    if (stockVerificationEntity.LocationId > 0)
                    {
                        var location = await GetLocationGlobalQuantityAsync(stockVerificationEntity.LocationId, cancellationToken);
                        await IsLocationValidForStockVerificationAsync(productCode, customerId, location.Code!, cancellationToken);
                        if (stockVerificationEntity.QuantityReal == null)
                        {
                            stockVerificationEntity.Quantity = location.Quantity;
                            stockVerificationEntity.QuantityReal = stockVerificationEntity.Quantity;
                        }
                    }
                }
                int burstPickingId = await PickingInActionAsync(customerId, productCode, cancellationToken);
                if (burstPickingId > 0)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[burstPickingId]", burstPickingId.ToString(CultureInfo.InvariantCulture) }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstPickingInProgress, errorParams, cancellationToken);
                }
                Restock? restock = await repository.GetQuery<Restock>()
                    .Where(r => r.CustomerId == customerId && r.ProductCode == productCode && r.State == 0)
                    .FirstOrDefaultAsync(cancellationToken);
                if (restock != null)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReplenishmentInProgress, cancellationToken);

                }
                int ReceiptTransfertQuantity = await repository.GetQuery<Product>()
                    .Where(rt => rt.CustomerId == customerId && rt.ProductCode == productCode)
                    .Select(rt => rt.ReceiptTransfertQuantity)
                    .FirstOrDefaultAsync(cancellationToken);
                if (ReceiptTransfertQuantity > 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReplenishmentInProgress, cancellationToken);
                }
                string orderNumbers = string.Empty;
                List<BurstGlobal> burstGlobals = await repository.GetQuery<BurstGlobal>()
                    .Where(bg => bg.CustomerId == customerId && bg.ProductCode == productCode && bg.State == 0)
                    .ToListAsync(cancellationToken);
                if (burstGlobals.Count>0)
                {
                    orderNumbers = string.Join(", ", burstGlobals
                        .Select(bg => bg.OrderNumber)
                        .Where(o => !string.IsNullOrWhiteSpace(o)));

                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[orderNumbers]", orderNumbers }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SingleProductPreparationInProgress, errorParams, cancellationToken);

                }
                if (await ProductHaveBurstDockingAsync(customerId, productCode, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CrossdockingPreparationInProgress, cancellationToken);
                }

            await repository.ExecuteInTransactionAsync(async () =>
            {
                foreach (StockVerificationResult stockVerificationEntity in stockVerificationResults)
                {
                    var location = await GetLocationGlobalQuantityAsync(stockVerificationEntity.LocationId, cancellationToken);
                    await IsLocationValidForStockVerificationAsync(productCode, customerId, location!.Code, cancellationToken);
                    int quantityLocation = location.Quantity;
                    string? productCodeVerification = await repository.GetQuery<Location>()
                        .Where(x => x.CustomerId == customerId && x.Code == stockVerificationEntity.Location)
                        .Select(x => x.ProductCode).FirstOrDefaultAsync(cancellationToken);
                    if (!string.Equals(productCodeVerification, productCode))
                    {
                        quantityLocation = 0;
                    }

                    if (stockVerificationEntity.Quantity > stockVerificationEntity.QuantityReal)
                    {
                        if (quantityLocation > 0)
                        {
                            int regulLocation = stockVerificationEntity.Quantity.Value - stockVerificationEntity.QuantityReal.Value;
                            var locationTemp = await RetrieveLocationGlobalQuantityAsync(stockVerificationEntity.LocationId, regulLocation, cancellationToken);
                            if (locationTemp.Quantity < 1)
                            {
                                await OpenFreeLocationGlobalAsync(stockVerificationEntity.LocationId, true, cancellationToken);
                            }
                        }
                    }
                    else if (stockVerificationEntity.Quantity < stockVerificationEntity.QuantityReal)
                    {
                        int regulLocation = stockVerificationEntity.QuantityReal.Value - stockVerificationEntity.Quantity.Value;
                        if (quantityLocation == 0)
                        {
                            if (!String.IsNullOrEmpty(productCodeVerification) && productCode != productCodeVerification)
                            {
                                await SetProductCodeAndQuantityForGlobalLocationAsync(stockVerificationEntity.LocationId, regulLocation, customerId, productCode, cancellationToken);

                                int burstPickingIdSecondProduct = await PickingInActionAsync(customerId, productCodeVerification, cancellationToken);

                                if (burstPickingIdSecondProduct > 0)
                                {
                                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                                    {
                                        { "[productCode]", productCodeVerification },
                                        { "[orderNumbers]", orderNumbers }
                                    };
                                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SingleProductPreparationInProgressForProduct, errorParams, cancellationToken);
                                }

                                List<BurstGlobal> burstGlobalsforProductVerify = await repository.GetQuery<BurstGlobal>()
                                .Where(bg => bg.CustomerId == customerId && bg.ProductCode == productCodeVerification && bg.State == 0)
                                .ToListAsync(cancellationToken);
                                if (burstGlobalsforProductVerify.Count > 0)
                                {
                                    orderNumbers = string.Join(", ", burstGlobalsforProductVerify
                                        .Select(bg => bg.OrderNumber)
                                        .Where(o => !string.IsNullOrWhiteSpace(o)));
                                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationImpossible, new Dictionary<string, string> { { "[productCode]", productCodeVerification }, { "[orderNumbers]", orderNumbers } }, cancellationToken);
                                }

                                await RecalculProductQuantitiesAsync(customerId, productCodeVerification, false, login, comment, chefEquipe, cancellationToken);

                                int groupNumber = await GetMaxGroupVerificationAsync(cancellationToken) + 1;

                                string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, productCodeVerification, cancellationToken);
                                if (string.IsNullOrEmpty(productCodeInternal))
                                {
                                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFoundOrNotLinked, cancellationToken);
                                }

                                await createStockVerification(stockVerificationEntity.CustomerId, productCodeInternal, 1, groupNumber, login, 1303, cancellationToken);

                                burstPickingIdSecondProduct = await PickingInActionAsync(customerId, productCodeVerification, cancellationToken);

                                if (burstPickingIdSecondProduct > 0)
                                {
                                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                                    {
                                        { "[burstPickingId]", burstPickingIdSecondProduct.ToString(CultureInfo.InvariantCulture) }
                                    };
                                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstPickingInProgressRetry, errorParams, cancellationToken);
                                }
                            }
                            else
                            {
                                await SetProductCodeForGlobalLocationAsync(stockVerificationEntity.LocationId, regulLocation, productCode, customerId);
                            }
                        }
                        else
                        {
                            await AddLocationGlobalQuantityAsync(stockVerificationEntity.LocationId, regulLocation);
                        }
                    }
                }

                await RecalculProductQuantitiesAsync(customerId, productCode, false, login, comment, chefEquipe, cancellationToken);

                burstPickingId = await PickingInActionAsync(customerId, productCode, cancellationToken);

                if (burstPickingId > 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstInProgress, new Dictionary<string, string> { { "[burstPickingId]", burstPickingId.ToString() } }, cancellationToken);
                }

                await UpdateStateStockVerificationAsync(stockVerificationResults[0].GroupNumber, 2, login, cancellationToken);
                await CreateStockMovementAsync(customerId, productCode, cancellationToken);
            }, cancellationToken);
        }

        public async Task RecalculProductQuantitiesAsync(int customerId, string productCode, bool inventory, string login, string comment, bool chefEquipe, CancellationToken cancellationToken)
        {
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            List<LocationMobileResult> locationMobileResults = await returnService.GetLocationsForProductCodeAsync(customerId, productCode, false, false, cancellationToken);
            int quantityTotal = locationMobileResults.Sum(x => x.Quantity);

            int quantityBeforeRegul = await GetProductQuantityAsync(customerId, productCode, cancellationToken);
            await SetProductQuantityAsync(customerId, productCode, quantityTotal, cancellationToken);
            int regulQuantity = quantityTotal - quantityBeforeRegul;

            int seuilMail = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.ProductSheetConsts.VERIFICATION_STOCK_SEUIL_MAIL, cancellationToken));
            int seuilChef = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, AppConsts.ProductSheetConsts.VERIFICATION_STOCK_SEUIL_CHEF, cancellationToken));
            if (inventory)
            {
                if (regulQuantity > 0)
                {
                    StockEvent stockEvent = new StockEvent
                    {
                        CustomerId = customerId,
                        ProductCode = productCode,
                        MovementCode = "51",
                        MovementId = string.Empty,
                        Date = DateTime.Today,
                        Time = DateTime.Now.TimeOfDay,
                        Login = login,
                        QuantityStock = quantityTotal,
                        QuantityMovement = Math.Abs(regulQuantity),
                        Comment = string.Empty,
                        LocationNumber = string.Empty,
                        LocationNumberTarget = string.Empty,
                        SupplierArrivalRetailId = string.Empty,
                        QuantityVariant = 1,
                        SupplierArrivalRetailDate = null

                    };
                    await CreateStockEventAsync(stockEvent, cancellationToken);
                }
                else if (regulQuantity < 0)
                {
                    StockEvent stockEvent = new StockEvent
                    {
                        CustomerId = customerId,
                        ProductCode = productCode,
                        MovementCode = "41",
                        MovementId = string.Empty,
                        Date = DateTime.Today,
                        Time = DateTime.Now.TimeOfDay,
                        Login = login,
                        QuantityStock = quantityTotal,
                        QuantityMovement = Math.Abs(regulQuantity),
                        Comment = string.Empty,
                        LocationNumber = string.Empty,
                        LocationNumberTarget = string.Empty,
                        SupplierArrivalRetailId = string.Empty,
                        QuantityVariant = 1,
                        SupplierArrivalRetailDate = null

                    };
                    await CreateStockEventAsync(stockEvent, cancellationToken);
                }
            }
            else
            {
                string level = "1";
                if (Math.Abs(regulQuantity) > seuilChef)
                {
                    if (!chefEquipe)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockMovementNotAllowed, cancellationToken);
                    }
                    level = "2";
                }
                if (Math.Abs(regulQuantity) > seuilMail)
                {
                    if (string.IsNullOrEmpty(comment))
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CommentIsMandatory, cancellationToken);
                    }

                    ProductResult productEntity = await toolsService.GetProductInformationAsync(customerId, productCode, cancellationToken);

                    string email = await GetWarehouseEmailAsync(customerId,cancellationToken) + ";" + globalCustomerService.GetParameterValueAsync(customerId, "mail_regul", cancellationToken);

                    string customerName = customerInfoResults!.Name;

                    var emailContent = new StringBuilder();

                    emailContent.Append("<body style='font-family: Calibri;font-size: 14px;'>");
                    emailContent.Append("Régule niveau : ").Append(level).Append("<br/><br/>");

                    emailContent.Append("Utilisateur : <b>").Append(login).Append("</b><br/><br/>");
                    emailContent.Append("Client : ").Append(customerName).Append("<br/>");
                    emailContent.Append("Référence produit : ").Append(productCode).Append("<br/>");
                    emailContent.Append("Libellé produit : ").Append(productEntity.Title).Append("<br/>");
                    emailContent.Append("Prix de vente produit : ").Append(productEntity.UnitPriceTTC).Append("<br/><br/>");

                    emailContent.Append("Emplacement(s) :<br/>");

                    foreach (LocationMobileResult locationMobileEntity in locationMobileResults)
                    {
                        emailContent.Append(locationMobileEntity.Code).Append("<br/>");
                    }

                    emailContent.Append("<br/>");
                    emailContent.Append("Ancienne quantité : ").Append(quantityBeforeRegul.ToString(CultureInfo.InvariantCulture)).Append("<br/>");
                    emailContent.Append("Nouvelle quantité : ").Append(quantityTotal.ToString(CultureInfo.InvariantCulture)).Append("<br/><br/>");
                    emailContent.Append("Commentaire : ").Append(comment).Append("<br/><br/>");

                    decimal totalValue = regulQuantity * productEntity.UnitPriceTTC;

                    if (totalValue > 0)
                    {
                        emailContent.Append("<font color='green'>");
                    }
                    else
                    {
                        emailContent.Append("<font color='red'><b>");
                    }

                    emailContent.Append("Valeur : ").Append(totalValue.ToString(CultureInfo.InvariantCulture)).Append("</b></font></body>");
                    MailRequest mailRequest = new MailRequest
                    {
                        ToEmails = new List<string> { email.Trim(';') },
                        Subject = "Alerte régule niveau " + level + " client " + customerName,
                        Body = emailContent.ToString(),
                        Attachments = new List<IFormFile>()
                    };
                    await mailService.SendEmailAsync(mailRequest);

                }

                if (regulQuantity > 0)
                {
                    StockEvent stockEvent = new StockEvent
                    {
                        CustomerId = customerId,
                        ProductCode = productCode,
                        MovementCode = "50",
                        MovementId = string.Empty,
                        Date = DateTime.Today,
                        Time = DateTime.Now.TimeOfDay,
                        Login = login,
                        QuantityStock = quantityTotal,
                        QuantityMovement = Math.Abs(regulQuantity),
                        Comment = string.Empty,
                        LocationNumber = string.Empty,
                        LocationNumberTarget = string.Empty,
                        SupplierArrivalRetailId = string.Empty,
                        QuantityVariant = 1,
                        SupplierArrivalRetailDate = null

                    };
                    await CreateStockEventAsync(stockEvent, cancellationToken);
                }
                else if (regulQuantity < 0)
                {
                    StockEvent stockEvent = new StockEvent
                    {
                        CustomerId = customerId,
                        ProductCode = productCode,
                        MovementCode = "40",
                        MovementId = string.Empty,
                        Date = DateTime.Today,
                        Time = DateTime.Now.TimeOfDay,
                        Login = login,
                        QuantityStock = quantityTotal,
                        QuantityMovement = Math.Abs(regulQuantity),
                        Comment = string.Empty,
                        LocationNumber = string.Empty,
                        LocationNumberTarget = string.Empty,
                        SupplierArrivalRetailId = string.Empty,
                        QuantityVariant = 1,
                        SupplierArrivalRetailDate = null

                    };
                    await CreateStockEventAsync(stockEvent, cancellationToken);
                }
            }
            foreach (LocationMobileResult locationMobileEntity in locationMobileResults)
            {
                await UpdateReservedLocationAsync(locationMobileEntity.LocationId, 0, cancellationToken);
            }
            Dictionary<int, int> reservationLocations = await GetLocationReservedQuantityAsync(productCode, customerId, cancellationToken);
            Dictionary<int, int> reservationLocationsGlobal = await GetLocationReservedGlobalQuantityAsync(productCode, customerId, cancellationToken);
            Dictionary<int, int> dicoReservationLocation = new Dictionary<int, int>();
            foreach (var reservationLocation in reservationLocations)
            {
                int locationId = reservationLocation.Key;
                int quantity = reservationLocation.Value;

                if (!dicoReservationLocation.ContainsKey(locationId))
                {
                    dicoReservationLocation[locationId] = 0;
                }

                dicoReservationLocation[locationId] += quantity;
            }
            foreach (var reservationLocation in reservationLocationsGlobal)
            {
                int locationId = reservationLocation.Key;
                int quantity = reservationLocation.Value;

                if (!dicoReservationLocation.ContainsKey(locationId))
                {
                    dicoReservationLocation[locationId] = 0;
                }

                dicoReservationLocation[locationId] += quantity;
            }
            foreach (KeyValuePair<int, int> keyValue in dicoReservationLocation)
            {
                await UpdateReservedLocationAsync(keyValue.Key, keyValue.Value,cancellationToken);
            }
            int totalReservedQuantity = await GetTotalReservedQuantityAsync(customerId, productCode, cancellationToken);
            await SetProductQuantityReservedAsync(customerId, productCode, totalReservedQuantity, cancellationToken);
            if (quantityTotal < totalReservedQuantity)
            {
                await SetProductQuantityReservedAsync(customerId, productCode, quantityTotal, cancellationToken);

                int quantityError = totalReservedQuantity - quantityTotal;

                Dictionary<string, string> ordersQuantityNotCompleted = await GetQuantityReservedByOrderNotCompleted(customerId, productCode);

                foreach (var orderQuantity in ordersQuantityNotCompleted)
                {
                    int currentOrderQuantity = int.Parse(orderQuantity.Value);

                    if (currentOrderQuantity >= quantityError)
                    {
                        await RetrieveReservedQuantityOrderAsync(customerId, orderQuantity.Key, productCode, quantityError,cancellationToken);
                        quantityError = 0;
                        break;
                    }
                    else
                    {
                        quantityError -= currentOrderQuantity;
                        await RetrieveReservedQuantityOrderAsync(customerId, orderQuantity.Key, productCode, currentOrderQuantity,cancellationToken);
                    }
                }

                if (quantityError > 0)
                {
                    Dictionary<string, string> ordersQuantityCompleted = await GetQuantityReservedByOrderCompleted(customerId, productCode);

                    foreach (var orderQuantity in ordersQuantityCompleted)
                    {
                        string orderNumber = orderQuantity.Key;
                        int currentOrderQuantity = int.Parse(orderQuantity.Value);

                        if (!await IsOrderStateAuthorizedToPassToIncomplete(orderNumber, customerId, cancellationToken))
                            continue;

                        if (currentOrderQuantity >= quantityError)
                        {
                            await RetrieveReservedQuantityOrderAsync(customerId, orderNumber, productCode, quantityError,cancellationToken);
                            quantityError = 0;
                            break;
                        }
                        else
                        {
                            quantityError -= currentOrderQuantity;
                            await RetrieveReservedQuantityOrderAsync(customerId, orderNumber, productCode, currentOrderQuantity, cancellationToken);
                        }

                        await quickAccessService.UpdateOrderStateAsync(customerId, orderNumber, "10", cancellationToken);

                        await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
                        {
                            OrderNumber = orderNumber,
                            EventCode = "20",
                            Comment = "Préparation annulée due à un réajustement de stock.",
                            LockCode = "0",
                            OrderState = "10",
                            Date = DateTime.Now
                        }, true, cancellationToken );

                    }

                }

                if (quantityError > 0)
                {
                    Dictionary<string, string> ordersQuantityBurst = await GetQuantityReservedByOrderBurstAsync(customerId, productCode, cancellationToken);
                    foreach (var orderQuantity in ordersQuantityBurst)
                    {
                        string orderNumber = orderQuantity.Key;
                        int currentOrderQuantity = int.Parse(orderQuantity.Value);
                        if (!await IsOrderStateAuthorizedToPassToIncomplete(orderNumber, customerId, cancellationToken))
                            continue;

                        if (currentOrderQuantity >= quantityError)
                        {
                            await RetrieveReservedQuantityOrderAsync(customerId, orderNumber, productCode, quantityError,cancellationToken);
                            quantityError = 0;
                        }
                        else
                        {
                            quantityError -= currentOrderQuantity;
                            await RetrieveReservedQuantityOrderAsync(customerId, orderNumber, productCode, currentOrderQuantity,cancellationToken);
                        }

                        await DeleteBurstRetailAsync(orderNumber, "10", customerId, login, cancellationToken);

                        if (quantityError == 0)
                            break;
                    }
                }

            }
            locationMobileResults = await returnService.GetLocationsForProductCodeAsync(customerId, productCode, true, false, cancellationToken);
            foreach (LocationMobileResult locationMobileEntity in locationMobileResults)
            {
                if (locationMobileEntity.ReservedQuantity > locationMobileEntity.Quantity)
                {
                    int quantityError = locationMobileEntity.ReservedQuantity - locationMobileEntity.Quantity;

                    var burstGlobal = await GetQuantityInBurstGlobalAsync(locationMobileEntity.LocationId, cancellationToken);
                    var burstRetail = await GetQuantityInBurstAsync(locationMobileEntity.LocationId, cancellationToken);

                    var ordersQuantityBurstGlobal = burstGlobal
                        .Concat(burstRetail)
                        .GroupBy(kv => kv.Key)
                        .ToDictionary(g => g.Key, g => g.Sum(kv => kv.Value));

                    foreach (var (orderNumber, quantity) in ordersQuantityBurstGlobal)
                    {
                        if (quantity >= quantityError)
                        {
                            await DeleteBurstRetailAsync(orderNumber, "116", customerId, login, cancellationToken);
                            break;
                        }

                        quantityError -= quantity;
                        await DeleteBurstRetailAsync(orderNumber, "116", customerId, login, cancellationToken);
                    }
                    List<string> ordersCompleteAnomalie = await GetQuantityReservedByOrderCompletedAnomalieAsync(customerId, productCode, cancellationToken);

                    foreach (string orderCompleteAnomalie in ordersCompleteAnomalie)
                    {
                        await quickAccessService.UpdateOrderStateAsync(customerId, orderCompleteAnomalie, "10", cancellationToken);

                        await quickAccessService.CreateOrderEventAsync(new Domain.RequestModels.CreateOrderEventCommand
                        {
                            OrderNumber = orderCompleteAnomalie,
                            EventCode = "20",
                            Comment = "Préparation annulée due à un réajustement des reservations.",
                            LockCode = "0",
                            OrderState = "10",
                            Date = DateTime.Now
                        }, true, cancellationToken);
                    }
                }
            }
        }

        public async Task<LocationProductVerifyResponse> HandleLocationTextChangeProductVerifyAsync(int groupNumber,
            string locationText, string productCodeText, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            string productCode = string.Empty;
            string location = string.Empty;
            int ddlPrductVariantId = 0;
            var stockVerificationResults = await GetStockVerificationListfromCacheAsync(groupNumber,ctx);
            if (stockVerificationResults != null && stockVerificationResults.Count > 0)
            {
                productCode = stockVerificationResults[0].ProductCode;
            }
            if (string.IsNullOrWhiteSpace(productCode) || stockVerificationResults == null || stockVerificationResults.Count == 0)
            {
                productCode = await toolsService.GetProductCodeAsync(customerId, productCodeText, ctx);
            }
            if (locationText!.Length < 12)
            {
                if (stockVerificationResults != null && stockVerificationResults.Count > 0)
                {
                    var locationCode = await GetLocationBaseAsync(customerId, locationText, stockVerificationResults[0].ProductCode, false, true, ctx);
                    await IsLocationValidForStockVerificationAsync(stockVerificationResults[0].ProductCode, customerId, locationCode, ctx);
                    location = locationCode;
                }
            }
            int? productVariantId = await GetProductVariantIdByLocationAsync(customerId, locationText, ctx);
            await IsLocationValidForStockVerificationAsync(productCode, customerId, locationText, ctx);
            if (productVariantId != null)
            {
                ddlPrductVariantId = productVariantId.Value;
            }
            return new LocationProductVerifyResponse
            {
                LocationCode = location,
                DDLProductVariantId = ddlPrductVariantId
            };
        }

        public async Task<HandleLotTextChangeProductVerifyResponse> HandleLotTextChangeProductVerifyAsync(string lotText, string? dateLotText, string productCode, CancellationToken ctx)
        {
            int customerId = userContext.CustomerId;
            ReadLotCodeResult result = await toolsService.ReadLotCodeAsync(customerId, lotText, dateLotText, ctx);
            if (string.IsNullOrEmpty(dateLotText))
            {
                var date = GetProductLotDateAsync(customerId, productCode, lotText, ctx);
            }
            return new HandleLotTextChangeProductVerifyResponse
            {
                LotCode = result.LotCode,
                LotDate = result.LotDate
            };

        }

        public async Task<List<ItemListResult>> GetCustomersForWarehouse(int warehouseId, CancellationToken ctx)
        {
            var query = repository.GetQuery<Customer>().AsNoTracking()
                .Where(c => c.WarehouseId == warehouseId && c.IsActive == 1 && c.Type != 1);

            var customers = await query
                         .OrderBy(c => c.Code)
                         .Select(c => new ItemListResult
                         {
                             Id = c.CustomerId.ToString(CultureInfo.InvariantCulture),
                             Label = c.Name ?? c.Code ?? string.Empty
                         })
                         .ToListAsync(ctx);

            return customers;
        }

        public async Task<List<StockVerificationResult>> GetVerificationGroupAsync(int selectedWarhehouseId, int selectedCustomerId, CancellationToken ctx)
        {
            List<int> customerIds = new List<int>();
            if (selectedCustomerId != -1)
            {
                customerIds.Add(selectedCustomerId);
            }
            else
            {
                customerIds.AddRange(await toolsService.GetCustomersIdOfWarehouseAsync(selectedWarhehouseId, true, null, ctx));
            }
            var query = repository.GetQuery<StockVerification>().Where(sv => sv.State != 2 && customerIds.Contains(sv.CustomerId));

            var groupedData = await query
                .GroupBy(sv => new
                {
                    sv.GroupNumber,
                    sv.Type,
                    sv.Login,
                    sv.ProductCode
                })
                .Select(g => new StockVerificationResult
                {
                    GroupNumber = g.Key.GroupNumber,
                    ProductCode = g.Key.ProductCode ?? string.Empty,
                    Type = g.Key.Type,
                    Login = g.Key.Login ?? string.Empty,
                    LocationId = g.Count(),
                    CreatedDate = g.Min(x => x.CreatedDate)
                })
                .OrderBy(x => x.CreatedDate)
                .ToListAsync(ctx);

            return groupedData;
        }

        public async Task UpdateProductForProductSheet(ProductResult productResult, CancellationToken cancellationToken = default)
        {
            Product? product = ProductHelper.MapProductResultToProduct(productResult);   
            await repository.UpdateAsync<Product>(product, cancellationToken:cancellationToken);
            await UpdateProductPackageCodeAsync(product.CustomerId, product.ProductCode, product.PackingTypeCode, true);
            if (product.ProductCode.ToUpper() == AppConsts.ProductSheetConsts.NUL || product.ProductCode.ToUpper() == AppConsts.ProductSheetConsts.PALETTE)
            {
                await UpdateProductCategoryTypeCodeAsync(product.CustomerId, product.ProductCode, "1",cancellationToken);
            }
            else
            {
                await UpdateProductCategoryTypeCodeAsync(product.CustomerId, product.ProductCode, "0", cancellationToken);
            }

        }

        public async Task<string> UpdateProductLotAsync(int productLotId, string productLotCode, DateTime productLotDate, CancellationToken cancellationToken = default)
        {
            ProductLot? productLot = await repository.GetQuery<ProductLot>()
                .FirstOrDefaultAsync(p => p.ProductLotId == productLotId, cancellationToken);

            if (productLot == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductLotNotFound, cancellationToken);
           
            productLot.ProductLotCode = productLotCode;
            productLot.ExpiredDate = productLotDate;

            await repository.UpdateAsync(productLot, cancellationToken: cancellationToken);
            var productCode = await repository.GetQuery<ProductLot>()
                                .Where(p => p.ProductLotId == productLotId)
                                .Select(p => p.ProductCode)
                                .FirstOrDefaultAsync(cancellationToken);
            return productCode ?? string.Empty;

        }

        public async Task<StandardListResult> GetProductLotRetailAsync(int productLotId,CancellationToken cancellationToken = default)
        {
            StandardListResult? data = await (
                from pl in repository.GetQuery<ProductLot>()
                join loc in repository.GetQuery<Location>()
                    on pl.ProductLotId equals loc.ProductLotId
                where pl.ProductLotId == productLotId
                select new StandardListResult
                {
                    Id = loc.Code ?? string.Empty,
                    Information = pl.ExpiredDate.ToString(CultureInfo.InvariantCulture),
                    Label = pl.ProductLotCode
                }
            ).FirstOrDefaultAsync(cancellationToken);
            return data ?? new StandardListResult();
        }
        
        public async Task OpenFreeLocationGlobalAsync(int? locationId, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location != null)
            {
                location.Quantity = 0;
                location.ReservedQuantity = 0;
                location.ProductCode = null;
                location.ProductLotId = null;
                location.ProductVariantId = null;
                location.Full = 0;
                location.CustomsDeclarationId = null;
                location.CustomsClearanceId = null;
                await repository.UpdateAsync(location, saveChanges: saveChanges, cancellationToken: cancellationToken);
            }
        }

        public async Task DeleteBurstRetailAsync(string orderNumber, string orderState, int customerId, string login, CancellationToken ctx)
        {
            if (!await IsOrderStateAuthorizedToPassToIncomplete(orderNumber, customerId, ctx))
            {
                return;
            }
            await quickAccessService.UpdateOrderStateAsync(customerId, orderNumber, orderState, ctx);
            await quickAccessService.CreateOrderEventAsync(new CreateOrderEventCommand
            {
                OrderNumber = orderNumber,
                EventCode = "20",
                Comment = "Préparation annulée due à un réajustement de stock.",
                LockCode = "0",
                OrderState = orderState,
                Date = DateTime.Now
            }, true, ctx);
            int burstId = await orderManagementService.GetBurstIdAsync(customerId, orderNumber, ctx);
            if (burstId > -1)
            {
                List<BurstRetailResult> burstRetailEntitiesDeleted = await GetBurstRetailsInBurstAsync(burstId, orderNumber, ctx);

                if (burstRetailEntitiesDeleted.Count > 0)
                {
                    var locationIds = burstRetailEntitiesDeleted
                        .Where(x => x.LocationId.HasValue)
                        .Select(x => x.LocationId!.Value)
                        .Distinct()
                        .ToList();

                    var quantityByLocation = burstRetailEntitiesDeleted
                        .Where(x => x.LocationId.HasValue)
                        .GroupBy(x => x.LocationId!.Value)
                        .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

                    await RemoveLocationReservedQuantityAsync(locationIds, quantityByLocation, ctx);

                    var productCodes = burstRetailEntitiesDeleted
                    .Select(x => x.ProductCode)
                    .Distinct()
                    .ToList();

                    // Pass list to the update method
                    await UpdateOrderRetailStateAsync(customerId, orderNumber, productCodes, 0, 0, ctx);
                    await DeleteBurstRetailDBAsync(burstId, orderNumber, ctx);

                    if (await GetBurstRetailsCountAsync(burstId, ctx) < 1)
                    {
                        await DeleteBurstAsync(burstId, true, ctx);
                    }
                }
            }

            List<BurstRetailResult> burstGlobalEntitiesDeleted = await GetBurstGlobalAsync(customerId, orderNumber, ctx);

            if (burstGlobalEntitiesDeleted.Count > 0)
            {
                var locationIds = burstGlobalEntitiesDeleted
                      .Where(x => x.LocationId.HasValue)
                      .Select(x => x.LocationId!.Value)
                      .Distinct()
                      .ToList();

                var quantityByLocation = burstGlobalEntitiesDeleted
                    .Where(x => x.LocationId.HasValue)
                    .GroupBy(x => x.LocationId!.Value)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

                await RemoveLocationReservedQuantityAsync(locationIds, quantityByLocation, ctx);

                var productCodes = burstGlobalEntitiesDeleted
                    .Select(x => x.ProductCode)
                    .Distinct()
                    .ToList();

                // Pass list to the update method
                await UpdateOrderRetailStateAsync(customerId, orderNumber, productCodes, 0, 0, ctx);
                await DeleteBurstGlobalAsync(customerId, orderNumber, true, ctx);
            }
        }
        
        public async Task<ProductVariantResult?> GetProductVariantRetailAsync(int productVariantId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<ProductVariant>()
                .Where(pv => pv.ProductVariantId == productVariantId)
                .Select(pv => new ProductVariantResult
                {
                    ProductVariantId = pv.ProductVariantId,
                    Code = pv.ProductVariantCode,
                    Label = pv.Label,
                    Quantity = pv.Quantity
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        //==========

        private async Task<ProductResult> GetProductRetailAsync(int customerId, string productCode, bool historique, CancellationToken cancellationToken)
        {
            string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, productCode, cancellationToken);
            if (string.IsNullOrEmpty(productCodeInternal))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotExistForClient, cancellationToken);
            }
            ProductEntity? productEntity = await returnService.ToolsGetProductRetailAsync(customerId, productCode, cancellationToken);
            if (!historique)
            {
                productEntity!.LocationMobileResult = (await returnService.GetLocationsForProductCodeAsync(customerId, productCode, false, false, cancellationToken)).OrderBy(x => x.Reserve).ToList();
                foreach (LocationMobileResult locationMobileResult in productEntity.LocationMobileResult)
                {
                    if (locationMobileResult.ProductLotId > 0)
                    {
                        locationMobileResult.ProductLotCode = await GetProductLotCodeForLocationIdAsync(locationMobileResult.LocationId, cancellationToken);
                    }
                    if (locationMobileResult.ProductVariantId > 0)
                    {
                        ProductVariantResult? productVariant = await GetProductVariantRetailAsync(locationMobileResult.ProductVariantId, cancellationToken);
                        locationMobileResult.ProductVariantCode = productVariant?.Code;
                    }
                }
            }
            else
            {
                productEntity!.LocationMobileResult = await GetLocationsHistoriqueForProductCodeAsync(customerId, productCodeInternal, cancellationToken);
            }
            return productEntity.AdaptTo<ProductResult>();
        }

        private async Task<string> GetProductLotCodeForLocationIdAsync(int locationId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                .Join(
                    repository.GetQuery<ProductLot>(),
                    location => location.ProductLotId,
                    productLot => productLot.ProductLotId,
                    (location, productLot) => new { location, productLot }
                )
                .Where(x => x.location.LocationId == locationId)
                .Select(x => x.productLot.ProductLotCode)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
        }
        
        private async Task<int?> GetProductVariantIdByLocationAsync(int customerId, string locationPattern, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(locationPattern))
                return null;

            var needle = locationPattern.ToLowerInvariant();

            return await (
                from loc in repository.GetQuery<Location>()
                join pv in repository.GetQuery<ProductVariant>()
                    on loc.ProductVariantId equals pv.ProductVariantId
                where loc.CustomerId == customerId
                   && loc.Code.ToLower().Contains(needle)
                select (int?)pv.ProductVariantId
            ).FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<List<LocationMobileResult>> GetLocationsHistoriqueForProductCodeAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            List<LocationHistoryResult> results = await repository.GetSqlQuery<LocationHistoryResult>(
                    ProductSheetQueries.SQL_LOCATION_HISTORY_GET,
                    new MySqlParameter("CustomerId", customerId),
                    new MySqlParameter("ProductCode", productCode))
                .ToListAsync(cancellationToken);

            return results.Select(r => new LocationMobileResult
            {
                Code = r.Code,
                Type = r.Type
            }).ToList();
        }

        private async Task<int> GetMaxGroupVerificationAsync(CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<StockVerification>()
                .MaxAsync(sv => (int?)sv.GroupNumber, cancellationToken) ?? 0;
        }

        public async Task UpdateProductPackageCodeAsync(int customerId, string productCode, string packageCode, bool saveChanges, CancellationToken cancellationToken = default)
        {
            var product = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (product != null)
            {
                product.PackingTypeCode = packageCode;
                await repository.UpdateAsync(product, saveChanges, cancellationToken:cancellationToken);
            }
        }
        
        private async Task UpdateProductCategoryTypeCodeAsync(int customerId, string productCode, string categoryTypeCode, CancellationToken cancellationToken = default)
        {
            var product = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (product != null)
            {
                if (int.TryParse(categoryTypeCode, out int categoryTypeCodeInt))
                {
                    product.CategoryTypeCode = categoryTypeCodeInt;
                    await repository.UpdateAsync(product,cancellationToken : cancellationToken);
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CategoryTypeCodeInvalid, new Dictionary<string, string> { { "[categoryTypeCode]", categoryTypeCode } }, cancellationToken);
                }
            }
        }

        private async Task<string> GetLocationBaseAsync(int customerId, string location, string productCode, bool excludeFull, bool excludeEmpty, CancellationToken cancellationToken = default)
        {
            string locationResult = await GetLocationForBaseAsync(
                customerId,
                location,
                productCode,
                excludeFull,
                cancellationToken);

            if (string.IsNullOrEmpty(locationResult) && !excludeEmpty)
            {
                locationResult = await GetLocationForBaseAsync(
                    customerId,
                    location,
                    string.Empty,
                    excludeFull,
                    cancellationToken);
            }
            if (string.IsNullOrEmpty(locationResult))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoLocationAvailableWithThisBase, cancellationToken);
            }

            return locationResult;
        }

        private async Task<string> GetLocationForBaseAsync(int customerId, string location, string productCode, bool excludeFull, CancellationToken cancellationToken = default)
        {
            var loc = location.ToLowerInvariant();
            var query = repository.GetQuery<Location>().Where(l => l.CustomerId == customerId && l.Code.ToLower().StartsWith(loc));

            if (!string.IsNullOrEmpty(productCode))
            {
                query = query.Where(l => l.ProductCode == productCode);
            }
            else
            {
                query = query.Where(l => string.IsNullOrEmpty(l.ProductCode));
            }
            if (excludeFull)
            {
                query = query.Where(l => l.Full == 0);
            }
            var locationCode = await query
                .OrderBy(l => l.Code)
                .Select(l => l.Code)
                .FirstOrDefaultAsync(cancellationToken);

            return locationCode ?? string.Empty;
        }

        private async Task<LocationMobileResult> GetLocationRetailForProductCodeAsync(int customerId, string productCode, string location, CancellationToken cancellationToken = default)
        {
            var locationMobileEntities = await returnService.GetLocationsForProductCodeAsync(customerId, productCode, false, false,
                cancellationToken);

            var matchedLocation = locationMobileEntities
                .FirstOrDefault(l => l.Code.Equals(location)
                                     && l.Quantity > 0);

            if (matchedLocation != null)
            {
                return matchedLocation;
            }
            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoQuantityAssignedToLocation, cancellationToken);

        }

        private async Task<int> GetLocationQuantityAsync(int customerId, string location, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                .Where(l => l.CustomerId == customerId && l.Code == location)
                .Select(l => l.Quantity)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<int> GetLocationQuantityReservedAsync(int customerId, string location, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                .Where(l => l.CustomerId == customerId && l.Code == location)
                .Select(l => l.ReservedQuantity)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<string?> GetProductLotCodeForLocationAsync(int customerId, string location, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                         .Join(
                             repository.GetQuery<ProductLot>(),
                             loc => loc.ProductLotId,
                             lot => lot.ProductLotId,
                             (loc, lot) => new { loc, lot }
                         )
                         .Where(x => x.loc.CustomerId == customerId && x.loc.Code == location)
                         .Select(x => x.lot.ProductLotCode)
                         .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<int> RetrieveLocationQuantityAsync(
        int customerId,
        string location,
        int quantity,
        CancellationToken cancellationToken = default)
        {
            var loc = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.CustomerId == customerId && l.Code == location, cancellationToken);

            if (loc is null)
                return 0;

            loc.Quantity -= quantity;
            loc.Full = 0;

            await repository.UpdateAsync(loc, cancellationToken: cancellationToken);

            return loc.Quantity;
        }
        private async Task OpenFreeLocationAsync(int customerId,string location, CancellationToken cancellationToken = default)
        => await repository.GetQuery<Location>()
        .Where(l => l.CustomerId == customerId && l.Code == location)
        .ExecuteUpdateAsync(setters => setters
            .SetProperty(l => l.Quantity, 0)
            .SetProperty(l => l.ReservedQuantity, 0)
            .SetProperty(l => l.ProductCode, (string?)null)
            .SetProperty(l => l.ProductLotId, (int?)null)
            .SetProperty(l => l.ProductVariantId, (int?)null)
            .SetProperty(l => l.Full, 0)
            .SetProperty(l => l.CustomsDeclarationId, (int?)null)
            .SetProperty(l => l.CustomsClearanceId, (int?)null),
            cancellationToken);

        private async Task RemoveQuantityStockProductAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken = default)
         => await repository.GetQuery<Product>()
         .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
         .ExecuteUpdateAsync(setters => setters
             .SetProperty(p => p.Quantity, p => p.Quantity - quantity),
             cancellationToken);

        public async Task<int> GetProductQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var quantity = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .Select(p => (int?)p.Quantity)
                .FirstOrDefaultAsync(cancellationToken);

            return quantity ?? -1;
        }
        
        private async Task<LocationMobileResult?> GetLocationRetailAsync(int customerId, string location, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                .Where(l => l.CustomerId == customerId && l.Code == location)
                .Select(l => new LocationMobileResult
                {
                    Code = l.Code,
                    Full = l.Full,
                    LocationId = l.LocationId,
                    Quantity = l.Quantity,
                    Reserve = l.Reserve,
                    Sector = l.Sector,
                    ReservedQuantity = l.ReservedQuantity,
                    TransfertQuantity = l.TransfertQuantity,
                    Type = l.Type,
                    ProductLotId = l.ProductLotId ?? 0,
                    CustomsDeclarationId = l.CustomsDeclarationId ?? 0,
                    CustomsClearanceId = l.CustomsClearanceId ?? 0
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Location> GetLocationGlobalQuantityAsync(int? locationId, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .Where(l => l.LocationId == locationId)
                .Select(l => new Location
                {
                    Quantity = l.Quantity,
                    CustomerId = l.CustomerId,
                    ProductCode = l.ProductCode,
                    Code = l.Code
                })
                .FirstOrDefaultAsync(cancellationToken);

            return location ?? new Location
            {
                Quantity = 0,
                CustomerId = null,
                ProductCode = null,
            };
        }

        private async Task<List<StockVerificationResult>> GetVerificationRetailAsync(int groupNumber, bool respEntrepot, CancellationToken cancellationToken)
        {
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            List<StockVerificationEFQueryResult> result = await repository.GetSqlQuery<StockVerificationEFQueryResult>(ProductSheetQueries.SQL_VERIFICATION_RETAIL_GET, new MySqlParameter("GroupNumber", groupNumber)).ToListAsync(cancellationToken);
            List<StockVerificationResult> stockVerificationResults = result.AdaptTo<List<StockVerificationResult>>();
            var dbLogin = stockVerificationResults[0].Login ?? string.Empty;
            if (stockVerificationResults == null || stockVerificationResults.Count == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.GroupNumberNotExist, cancellationToken);
            }

            if (!string.IsNullOrEmpty(dbLogin) && dbLogin != dbLogin.ToUpper(CultureInfo.InvariantCulture) && !respEntrepot)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationInProgress, new Dictionary<string, string> { { "[login]", stockVerificationResults[0].Login } }, cancellationToken);
            }
            List<LocationMobileResult> locationMobileResults = await returnService.GetLocationsForProductCodeAsync(stockVerificationResults[0].CustomerId, stockVerificationResults[0].ProductCode, true, false, cancellationToken);
            List<StockVerificationResult> listStockVerificationResult = new List<StockVerificationResult>();
            listStockVerificationResult.AddRange(stockVerificationResults);
            foreach (LocationMobileResult locationMobileResult in locationMobileResults)
            {
                if (locationMobileResult.TransfertQuantity > 0)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TransferInProgress, cancellationToken);
                }
                bool stockVerificationFound = false;
                foreach (StockVerificationResult stockVerificationEntity in stockVerificationResults)
                {
                    if (stockVerificationEntity.Location == locationMobileResult.Code)
                    {
                        stockVerificationFound = true;
                        break;
                    }
                }
                if (!stockVerificationFound)
                {
                    int warehouseId = customerInfoResults!.WarehouseId;

                    StockVerificationResult stockVerificationResult = new StockVerificationResult();
                    stockVerificationResult.CreatedDate = stockVerificationResults[0].CreatedDate;
                    stockVerificationResult.CustomerId = stockVerificationResults[0].CustomerId;
                    stockVerificationResult.GroupNumber = stockVerificationResults[0].GroupNumber;
                    stockVerificationResult.Location = locationMobileResult.Code;
                    stockVerificationResult.Login = stockVerificationResults[0].Login;
                    stockVerificationResult.ProductCode = stockVerificationResults[0].ProductCode;
                    stockVerificationResult.State = stockVerificationResults[0].State;
                    stockVerificationResult.Type = stockVerificationResults[0].Type;
                    listStockVerificationResult.Add(await createStockVerificationAsync(warehouseId, stockVerificationResult, login, 1308, cancellationToken));
                }
            }
            foreach (StockVerificationResult stockVerificationEntity in stockVerificationResults)
            {
                if (stockVerificationEntity.CustomerId != stockVerificationResults[0].CustomerId)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[groupNumber]", groupNumber.ToString(CultureInfo.InvariantCulture) } };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationCreationError, errorParams, cancellationToken);
                }
            }

            foreach (StockVerificationResult stockVerificationEntity in listStockVerificationResult)
            {
                if (stockVerificationEntity.CustomerId != stockVerificationResults[0].CustomerId)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "[groupNumber]", groupNumber.ToString(CultureInfo.InvariantCulture) }
                    };
                    await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationCreationError, errorParams, cancellationToken);
                }
            }
            return stockVerificationResults;
        }

        private async Task<int> TransfertAsync(string productCode, string locationSource, string locationCible, int quantity, int? productVariantId, bool variantAction, bool locationVariant, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            Location? locationSourceRecord = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.Code == locationSource && l.WarehouseId == customerInfoResults!.WarehouseId, cancellationToken);
            if (locationSourceRecord == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoProductQuantityAssignedToLocation, cancellationToken);
            }
            Location? locationCibleRecord = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.Code == locationCible && l.WarehouseId == customerInfoResults!.WarehouseId, cancellationToken);

            if (locationCibleRecord!.CustomerId != customerId || !"UIMPDTQ".Contains(locationSourceRecord.Type))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotExistOrNotAssignedToClient, cancellationToken);
            }
            if (!string.IsNullOrEmpty(locationCibleRecord.ProductCode) && !string.Equals(productCode, locationCibleRecord.ProductCode, StringComparison.OrdinalIgnoreCase))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[productCode]", locationCibleRecord!.ProductCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationAlreadyAssignedToProduct, errorParams, cancellationToken);
            }

            if (quantity > (locationSourceRecord.Quantity - locationSourceRecord.ReservedQuantity - locationSourceRecord.TransfertQuantity))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[transferQuantity]", quantity.ToString(CultureInfo.InvariantCulture) },
                    { "[maxTransferableQuantity]", (locationSourceRecord.Quantity - locationSourceRecord.ReservedQuantity).ToString(CultureInfo.InvariantCulture) }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TransferQuantityExceedsLimit, errorParams, cancellationToken);
            }
            if (locationSourceRecord.CustomsDeclarationId > 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.CustomsLocationTransferNotAllowed, cancellationToken);
            }

            if (locationSourceRecord.ProductLotId.HasValue && locationCibleRecord.ProductLotId.HasValue && locationSourceRecord!.ProductLotId.Value != locationCibleRecord.ProductLotId.Value)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LotMismatchBetweenLocations, cancellationToken);
            }
            else if (locationCibleRecord.ProductLotId.HasValue)
            {
                await UpdateProductLotIdAsync(locationCibleRecord.LocationId, locationCibleRecord.ProductLotId.Value, cancellationToken);
            }
            if (string.Equals(locationSource, locationCible, StringComparison.OrdinalIgnoreCase))
            {
                if (locationVariant)
                {
                    ProductVariant? productvariant = await repository.GetQuery<ProductVariant>().FirstOrDefaultAsync(l => l.ProductVariantId == productVariantId, cancellationToken);
                    if (productvariant!.Quantity > 0 && locationSourceRecord.Quantity % productvariant.Quantity != 0)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TransformationQuantityNotMultipleOfPCB, cancellationToken);
                    }

                    await SetLocationVariantAsync(locationCibleRecord.LocationId, productVariantId!.Value, cancellationToken);
                    int stockQuantity = await GetProductQuantityAsync(customerId, productCode, cancellationToken);
                    StockEvent stockEvent = new StockEvent
                    {
                        CustomerId = customerId,
                        ProductCode = productCode,
                        MovementCode = "81",
                        Date = DateTime.Today,
                        Time = DateTime.Now.TimeOfDay,
                        Login = login,
                        QuantityStock = stockQuantity,
                        QuantityMovement = quantity,
                        Comment = string.Empty,
                        LocationNumber = locationSource,
                        LocationNumberTarget = locationCible,
                        SupplierArrivalRetailId = string.Empty,
                        QuantityVariant = 1,
                        SupplierArrivalRetailDate = null
                    };
                    await CreateStockEventAsync(stockEvent, cancellationToken);
                    return 0;
                }
                else
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SourceAndTargetLocationsIdentical, cancellationToken);
                }
            }
            else if (!string.IsNullOrEmpty(locationCibleRecord.ProductCode) && locationCibleRecord.ProductVariantId != productVariantId)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TargetLocationVariantMismatch, cancellationToken);
            }
            else if (productVariantId.HasValue)
            {
                await SetLocationVariantAsync(locationCibleRecord.LocationId, productVariantId.Value, cancellationToken);
            }
            Location loc = await RetrieveLocationGlobalQuantityAsync(locationSourceRecord.LocationId, quantity, cancellationToken);
            if (loc.Quantity < 1)
            {
                await OpenFreeLocationGlobalAsync(locationSourceRecord.LocationId, true, cancellationToken);
            }
            if (!String.IsNullOrEmpty(locationCibleRecord.ProductCode) && productCode.ToUpper(CultureInfo.InvariantCulture) == locationCibleRecord.ProductCode.ToUpper(CultureInfo.InvariantCulture))
            {
                await AddLocationGlobalQuantityAsync(locationCibleRecord.LocationId, quantity, cancellationToken);
            }
            else
            {
                await AffectLocationAsync(locationCibleRecord.LocationId, customerId, login, cancellationToken);
                await SetProductCodeAndQuantityForGlobalLocationAsync(locationCibleRecord.LocationId, quantity, customerId, productCode, cancellationToken);
            }
            int stockQuantity1 = await GetProductQuantityAsync(customerId, productCode, cancellationToken);
            StockEvent se = new StockEvent
            {
                CustomerId = customerId,
                ProductCode = productCode,
                MovementCode = "81",
                Date = DateTime.Today,
                Time = DateTime.Now.TimeOfDay,
                Login = login,
                QuantityStock = stockQuantity1,
                QuantityMovement = quantity,
                Comment = string.Empty,
                LocationNumber = locationSource,
                LocationNumberTarget = locationCible,
                SupplierArrivalRetailId = string.Empty,
                QuantityVariant = 1,
                SupplierArrivalRetailDate = null
            };
            await CreateStockEventAsync(se, cancellationToken);
            if (variantAction)
            {
                await RetreiveProductVariantActionQuantityAsync(customerId, productCode, quantity, cancellationToken);
                int variantActionQuantity = await GetProductVariantActionQuantityAsync(customerId, productCode, cancellationToken);
                if (variantActionQuantity < 1)
                {
                    await DeleteProductVariantActionAsync(customerId, productCode, cancellationToken);
                }
            }
            if (await VerificationStockExistAsync(customerId, productCode, cancellationToken))
            {
                List<StockVerification> oldVerifications = await repository.GetQuery<StockVerification>()
                    .Where(sv =>
                        sv.CustomerId == customerId &&
                        sv.ProductCode == productCode &&
                        (sv.State == 0 || sv.State == 1))
                    .ToListAsync(cancellationToken);

                if (oldVerifications.Count > 0)
                {
                    await repository.RemoveRangeAsync(oldVerifications, cancellationToken: cancellationToken);
                }
                await returnService.CreateSortingVerificationForProductCodeAsync(productCode, 1, 8888, cancellationToken);
            }
            return 1;
        }

        private async Task RemoveQuantiteRebusDBAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken)
        {
            var product = await repository.GetQuery<Product>()
                .FirstOrDefaultAsync(p => p.CustomerId == customerId && p.ProductCode == productCode, cancellationToken);

            if (product == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[productCode]", productCode },
                    { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) }
                };

                await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductForCustomerNotFound, errorParams, cancellationToken);
            }
            product!.RubbishQuantity = Math.Max(0, (product.RubbishQuantity ) - quantity);

            await repository.UpdateAsync(product, cancellationToken: cancellationToken);
        }
        
        private async Task UpdateProductLotIdAsync(int locationId, int productLotId, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationId]", locationId.ToString(CultureInfo.InvariantCulture) } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }
            location.ProductLotId = productLotId == 0 ? null : productLotId;
            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task SetLocationVariantAsync(int? locationId, int productVariantId, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);
            if (location == null)
            {
                Dictionary<string, string?> errorParams = new Dictionary<string, string?> { { "[locationId]", locationId.HasValue ? locationId?.ToString(CultureInfo.InvariantCulture) : string.Empty } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }

            location.ProductVariantId = productVariantId == 0 ? null : productVariantId;

            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task<Location> RetrieveLocationGlobalQuantityAsync(int? locationId, int quantity, CancellationToken cancellationToken = default)
        {
            var location = await repository
                .GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string?> errorParams = new Dictionary<string, string?> { { "[locationId]", locationId.HasValue ? locationId?.ToString(CultureInfo.InvariantCulture) : string.Empty } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }
            location.Quantity -= quantity;
            location.Full = 0;

            await repository.UpdateAsync(location, saveChanges: true, cancellationToken: cancellationToken);
            return location;
        }
        
        private async Task AddLocationGlobalQuantityAsync(int? locationId, int quantity, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string?> errorParams = new Dictionary<string, string?> { { "[locationId]", locationId.HasValue ? locationId?.ToString(CultureInfo.InvariantCulture) : string.Empty } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }
            location.Quantity = (location.Quantity) + quantity;

            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task AffectLocationAsync(int locationId, int customerId, string login, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationId]", locationId.ToString(CultureInfo.InvariantCulture) } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }

            location.CustomerId = customerId;
            location.UpdatedLogin = login;
            location.UpdatedDate = DateTime.UtcNow;

            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task SetProductCodeAndQuantityForGlobalLocationAsync(int? locationId, int quantity, int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string?> errorParams = new Dictionary<string, string?> { { "[locationId]", locationId.HasValue ? locationId?.ToString(CultureInfo.InvariantCulture) : string.Empty } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }

            location.CustomerId = customerId;
            location.Quantity = quantity;
            location.ProductCode = productCode;

            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task RetreiveProductVariantActionQuantityAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            var variantAction = await repository.GetQuery<ProductVariantAction>()
                .FirstOrDefaultAsync(pv =>
                    pv.CustomerId == customerId &&
                    pv.ProductCode == productCode,
                    cancellationToken);

            if (variantAction == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) },
                { "[productCode]", productCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductVariantActionNotFound, errorParams, cancellationToken);
            }
            variantAction!.Quantity = (variantAction.Quantity) - quantity;

            await repository.UpdateAsync(variantAction, cancellationToken: cancellationToken);
        }
        
        private async Task<int> GetProductVariantActionQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var quantity = await repository.GetQuery<ProductVariantAction>()
                .Where(pv => pv.CustomerId == customerId && pv.ProductCode == productCode)
                .Select(pv => (int?)pv.Quantity)
                .FirstOrDefaultAsync(cancellationToken);

            return quantity ?? 0;
        }
        
        private async Task DeleteProductVariantActionAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            List<ProductVariantAction> variantActions = await repository.GetQuery<ProductVariantAction>()
                .Where(pv => pv.CustomerId == customerId && pv.ProductCode == productCode)
                .ToListAsync(cancellationToken);

            if (variantActions.Count > 0)
            {
                foreach (var variantAction in variantActions)
                {
                    await repository.RemoveAsync(variantAction, cancellationToken: cancellationToken);
                }
            }
        }
        
        private async Task<bool> VerificationStockExistAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<StockVerification>()
                .AnyAsync(sv =>
                    sv.CustomerId == customerId &&
                    sv.ProductCode == productCode &&
                    (sv.State == 0 || sv.State == 1),
                    cancellationToken);
        }
        
        private async Task CreateStockEventAsync(StockEvent stockEvent, CancellationToken cancellationToken)
        {
            await repository.AddAsync(stockEvent, cancellationToken: cancellationToken);
        }
        
        private async Task<int> GetLocationIdAsync(int warehouseId, string location, CancellationToken cancellationToken = default)
        {
            var locationId = await repository.GetQuery<Location>()
                .Where(l => l.WarehouseId == warehouseId && l.Code == location)
                .Select(l => l.LocationId)
                .FirstOrDefaultAsync(cancellationToken);

            return locationId;
        }
        
        private async Task createStockVerification(int customerId, string productCode, int type, int groupNumber, string login, int origin, CancellationToken cancellationToken)
        {
            ProductEntity? productEntity = await returnService.ToolsGetProductRetailAsync(customerId, productCode, cancellationToken);
            List<LocationMobileResult> locationMobileResults = await returnService.GetLocationsForProductCodeAsync(customerId, productCode, true, false, cancellationToken);
            if (locationMobileResults.Count == 0)
            {
                StockVerificationResult stockVerificationResult = new StockVerificationResult();
                stockVerificationResult.BarCode = productEntity!.BarCode;
                stockVerificationResult.BarCodeInternal = productEntity.BarCodeInternal;
                stockVerificationResult.CreatedDate = DateTime.Now;
                stockVerificationResult.CustomerId = customerId;
                stockVerificationResult.ExternalCode = productEntity.ProductCodeExternal;
                stockVerificationResult.GroupNumber = groupNumber;
                stockVerificationResult.ProductCode = productEntity.ProductCode;
                stockVerificationResult.Type = type;

                await createStockVerificationAsync(0, stockVerificationResult, login, origin, cancellationToken);
            }
            else
            {
                foreach (LocationMobileResult locationMobileEntity in locationMobileResults)
                {
                    if ((type == 0 && locationMobileEntity.Reserve == 0) || type == 1)
                    {
                        StockVerificationResult stockVerificationResult = new StockVerificationResult();
                        stockVerificationResult.BarCode = productEntity!.BarCode;
                        stockVerificationResult.BarCodeInternal = productEntity.BarCodeInternal;
                        stockVerificationResult.CreatedDate = DateTime.Now;
                        stockVerificationResult.CustomerId = customerId;
                        stockVerificationResult.ExternalCode = productEntity.ProductCodeExternal;
                        stockVerificationResult.GroupNumber = groupNumber;
                        stockVerificationResult.LocationId = locationMobileEntity.LocationId;
                        stockVerificationResult.ProductCode = productEntity.ProductCode;
                        stockVerificationResult.Type = type;

                        await createStockVerificationAsync(0, stockVerificationResult, login, origin, cancellationToken);
                    }
                }
            }
        }
        
        private async Task<StockVerificationResult> createStockVerificationAsync(int warehouseId, StockVerificationResult stockVerificationResult, string login, int origin, CancellationToken cancellationToken)
        {
            if (stockVerificationResult.LocationId == 0)
            {
                stockVerificationResult.LocationId = await GetLocationIdAsync(warehouseId, stockVerificationResult.Location, cancellationToken);
            }

            if (stockVerificationResult.LocationId == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotFound, cancellationToken);
            }
            string productCodeInternal = await toolsService.GetProductCodeAsync(stockVerificationResult.CustomerId, stockVerificationResult.ProductCode, cancellationToken);
            ProductEntity? productEntity = await returnService.ToolsGetProductRetailAsync(stockVerificationResult.CustomerId, productCodeInternal, cancellationToken);
            if (productEntity == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductNotFound, cancellationToken);
            }
            stockVerificationResult.ProductCode = productEntity.ProductCode;
            stockVerificationResult.BarCode = productEntity.BarCode;
            stockVerificationResult.BarCodeInternal = productEntity.BarCodeInternal;
            stockVerificationResult.ExternalCode = productEntity.ProductCodeExternal;
            stockVerificationResult.StockVerificationId = await returnService.ToolsCreateStockVerificationAsync(stockVerificationResult, true, login, origin, cancellationToken);
            return stockVerificationResult;
        }
        
        private async Task UpdateStateStockVerificationAsync(int groupNumber, int state, string login, CancellationToken cancellationToken = default)
        {
            var stockVerifications = await repository.GetQuery<StockVerification>()
                .Where(sv => sv.GroupNumber == groupNumber)
                .ToListAsync(cancellationToken);

            if (stockVerifications.Count == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[groupNumber]", groupNumber.ToString(CultureInfo.InvariantCulture) } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationByGroupNotFound, errorParams, cancellationToken);
            }
            foreach (var sv in stockVerifications)
            {
                sv.Login = login;
                sv.State = state;
                sv.FinishedDate = (state == 2) ? DateTime.Now : null;
                await repository.UpdateAsync(sv, cancellationToken: cancellationToken);
            }

        }
        
        private async Task<Location> GetLocationByCodeAsync(string locationCode, CancellationToken cancellationToken)
        {
            var location = await repository.GetQuery<Location>()
                .Where(l => l.Code == locationCode)
                .FirstOrDefaultAsync(cancellationToken);

            return location ?? new Location
            {
                Quantity = 0,
                CustomerId = null,
                ProductCode = null
            };
        }
        
        private async Task IsLocationValidForStockVerificationAsync(string productCode, int customerId, string locationCode, CancellationToken cancellationToken)
        {

            var location = await GetLocationByCodeAsync(locationCode, cancellationToken);
            if (location.CustomerId.HasValue && customerId != location.CustomerId)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationCode]", location.Code! } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationAssignedToAnotherClient, errorParams, cancellationToken);
            }
            if (!string.IsNullOrWhiteSpace(location.ProductCode) && productCode != location.ProductCode)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationCode]", location.Code! } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationAssignedToAnotherReference, errorParams, cancellationToken);
            }
        }
        
        private async Task<int> LocationVerifiedAsync(StockVerificationResult stockVerificationResult, bool getLocationQuantity, string productLotCode, string productLotDate, int productVariantId, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(productLotCode))
            {
                DateTime productLotDateConverted = DateTime.Parse(productLotDate, CultureInfo.InvariantCulture);
                string? productLotCodeInLocation = await GetProductLotCodeForLocationAsync(stockVerificationResult.CustomerId, stockVerificationResult.Location, cancellationToken);
                int productLotId = await GetProductLotIdAsync(stockVerificationResult.ProductCode, productLotCode, cancellationToken);
                if (productLotCodeInLocation.ToUpper(CultureInfo.InvariantCulture) != productLotCode.ToUpper(CultureInfo.InvariantCulture))
                {
                    if (productLotId == -1)
                    {
                        await returnService.CreateProductLotsAsync(new List<ProductLot>
                        {
                            new ProductLot
                            {
                                ProductCode = stockVerificationResult.ProductCode,
                                ProductLotCode = productLotCode,
                                ExpiredDate = productLotDateConverted,
                                CustomerId = stockVerificationResult.CustomerId,
                                ReceiptQuantity = 0,
                                ReceiptRebutQuantity = 0,
                                ReceiptReserveQuantity = 0,
                            }
                        }, cancellationToken, true);
                        productLotId = await GetProductLotIdAsync(stockVerificationResult.ProductCode, productLotCode, cancellationToken);
                    }
                    await SetProductLotIdToLocationAsync(stockVerificationResult.CustomerId, stockVerificationResult.Location, productLotId, cancellationToken);
                    await UpdateProductDateLotAsync(productLotId, productLotDateConverted, cancellationToken);
                }
                else
                {
                    await UpdateProductDateLotAsync(productLotId, productLotDateConverted, cancellationToken);
                }

            }
            await SetLocationVariantAsync(stockVerificationResult.LocationId, productVariantId, cancellationToken);
            stockVerificationResult.Quantity = 0;
            if (getLocationQuantity)
            {
                var Location = await GetLocationGlobalQuantityAsync(stockVerificationResult.LocationId, cancellationToken);
                stockVerificationResult.Quantity = Location.Quantity;
            }
            await UpdateStockVerificationAsync(stockVerificationResult, cancellationToken);
            return stockVerificationResult.Quantity.Value;
        }
        
        private async Task<int> GetProductLotIdAsync(string productCode, string productLotCode, CancellationToken cancellationToken = default)
        {
            var productLotId = await repository.GetQuery<ProductLot>()
                .Where(pl => pl.ProductCode == productCode && pl.ProductLotCode == productLotCode)
                .Select(pl => pl.ProductLotId)
                .FirstOrDefaultAsync(cancellationToken);

            // If not found, return -1 (to match old behavior)
            return productLotId == 0 ? -1 : productLotId;
        }
        
        private async Task SetProductLotIdToLocationAsync(int customerId, string location, int productLotId, CancellationToken cancellationToken = default)
        {
            var entity = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.CustomerId == customerId && l.Code == location, cancellationToken);

            if (entity == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[location]", location.ToString() },
                    { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationNotFoundForCustomer, errorParams, cancellationToken);
            }

            entity.ProductLotId = productLotId == 0 ? null : productLotId;
            await repository.UpdateAsync(entity, cancellationToken: cancellationToken);
        }
        
        private async Task UpdateProductDateLotAsync(int productLotId, DateTime productLotDate, CancellationToken cancellationToken = default)
        {
            var productLot = await repository.GetQuery<ProductLot>()
                .FirstOrDefaultAsync(p => p.ProductLotId == productLotId, cancellationToken);

            if (productLot == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[productLotId]", productLotId.ToString() } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductLotNotFound, errorParams, cancellationToken);
            }

            productLot.ExpiredDate = productLotDate;
            await repository.UpdateAsync(productLot, cancellationToken: cancellationToken);
        }
        
        private async Task UpdateStockVerificationAsync(StockVerificationResult stockVerificationResult, CancellationToken cancellationToken)
        {
            var stockVerification = await repository.GetQuery<StockVerification>()
                .FirstOrDefaultAsync(sv => sv.StockVerificationId == stockVerificationResult.StockVerificationId, cancellationToken);

            if (stockVerification == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[stockVerificationId]", stockVerificationResult.StockVerificationId.ToString() } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.StockVerificationByIdNotFound, errorParams, cancellationToken);
            }
            stockVerification.Quantity = stockVerificationResult.Quantity;
            stockVerification.QuantityReal = stockVerificationResult.QuantityReal;

            await repository.UpdateAsync(stockVerification, cancellationToken: cancellationToken);
        }
        
        private async Task<int> PickingInActionAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var burstId = await (
                from burst in repository.GetQuery<Burst>()
                join burstRetail in repository.GetQuery<BurstRetail>()
                    on burst.BurstId equals burstRetail.BurstId
                where burstRetail.CustomerId == customerId
                      && burst.State == "30"
                      && burstRetail.ProductCode == productCode
                      && (burstRetail.Quantity - burstRetail.PickedQuantity) > 0
                select burst.BurstId
            ).FirstOrDefaultAsync(cancellationToken);

            return burstId;
        }
        
        private async Task<bool> ProductHaveBurstDockingAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var exists = await repository.GetQuery<BurstDocking>()
                .AnyAsync(bd =>
                    bd.CustomerId == customerId &&
                    bd.ProductCode == productCode &&
                    (bd.State == 0 || bd.State == 1),
                    cancellationToken);

            return exists;
        }
        
        private async Task SetProductCodeForGlobalLocationAsync(int? locationId, int quantity, string productCode, int customerId,
            CancellationToken cancellationToken = default)
        {
            var location = await repository.GetQuery<Location>()
                .FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

            if (location == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationId]", locationId.ToString() } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.LocationByIdNotFound, errorParams, cancellationToken);
            }
            location!.CustomerId = customerId;
            location.Quantity += quantity;
            location.ProductCode = productCode;

            await repository.UpdateAsync(location, cancellationToken: cancellationToken);
        }
        
        private async Task CreateStockMovementAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            StockMovement newMovement = new StockMovement
            {
                CustomerId = customerId,
                Code = productCode,
                Date = DateTime.Now,
                Type = 0
            };
            await repository.AddAsync(newMovement, cancellationToken: cancellationToken);
        }
        
        private async Task SetProductQuantityAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            var product = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) },
                    { "[productCode]", productCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductForCustomerNotFound, errorParams, cancellationToken);
            }
            product.Quantity = quantity;
            await repository.UpdateAsync(product, cancellationToken: cancellationToken);
        }
        
        private async Task<string?> GetWarehouseEmailAsync(int customerId, CancellationToken cancellationToken = default)
        {
            var email = await (
                from c in repository.GetQuery<Domain.Models.Customer>()
                join w in repository.GetQuery<Warehouse>()
                    on c.WarehouseId equals w.WarehouseId
                where c.CustomerId == customerId
                select w.ContactMail
            ).FirstOrDefaultAsync(cancellationToken);

            return email ?? string.Empty;
        }
        
        private async Task<Dictionary<int, int>> GetLocationReservedQuantityAsync(string productCode, int customerId, CancellationToken cancellationToken = default)
        {
            Dictionary<int?, int> tempResult = await (
                from b in repository.GetQuery<Burst>()
                join br in repository.GetQuery<BurstRetail>() on b.BurstId equals br.BurstId
                where b.State == "10"
                      && br.ProductCode == productCode
                      && b.CustomerId == customerId
                group br by br.LocationId into g
                select new
                {
                    LocationId = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                }
            ).ToDictionaryAsync(
                x => x.LocationId,
                x => x.TotalQuantity,
                cancellationToken
            );
            Dictionary<int, int> result = tempResult
                .Where(kvp => kvp.Key.HasValue)
                .ToDictionary(kvp => kvp.Key.Value, kvp => kvp.Value);

            return result;
        }

        private async Task<Dictionary<int, int>> GetLocationReservedGlobalQuantityAsync(string productCode, int customerId, CancellationToken cancellationToken = default)
        {
            Dictionary<int?, int> tempResult = await repository.GetQuery<BurstGlobal>()
                .Where(bg => bg.State == 0
                          && bg.ProductCode == productCode
                          && bg.CustomerId == customerId)
                .GroupBy(bg => bg.LocationId)
                .Select(g => new
                {
                    LocationId = g.Key,
                    Quantity = g.Count()
                })
                .ToDictionaryAsync(x => x.LocationId, x => x.Quantity, cancellationToken);

            Dictionary<int, int> result = tempResult
                .Where(kvp => kvp.Key.HasValue)
                .ToDictionary(kvp => kvp.Key.Value, kvp => kvp.Value);
            return result;
        }
        
        private async Task UpdateReservedLocationAsync(int locationId, int reservedQuantity, CancellationToken cancellationToken = default)
        {
            var affected = await repository.GetQuery<Location>()
                .Where(l => l.LocationId == locationId)
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(l => l.ReservedQuantity, reservedQuantity),
                    cancellationToken);

            if (affected == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string> { { "[locationId]", locationId.ToString(CultureInfo.InvariantCulture) } };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoLocationFoundById, errorParams, cancellationToken);
            }
        }
        
        private async Task<int> GetTotalReservedQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken = default)
        {
            var totalQuantity = await repository.GetSqlQuery<int>(ProductSheetQueries.SQL_PRODUCT_TOTAL_QUANTITY_RESERVED_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("ProductCode", productCode)).FirstOrDefaultAsync(cancellationToken); ;
            return totalQuantity;
        }
        
        private async Task SetProductQuantityReservedAsync(int customerId, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            var affected = await repository.GetQuery<Product>()
                .Where(p => p.CustomerId == customerId && p.ProductCode == productCode)
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(p => p.ReservedQuantity, quantity),
                    cancellationToken);

            if (affected == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) },
                    { "[productCode]", productCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoProductFoundForCustomer, errorParams, cancellationToken);
            }
        }
        
        private async Task<Dictionary<string, string>> GetQuantityReservedByOrderNotCompleted(int customerId, string productCode)
        {
            Dictionary<string, string> result = await repository.GetSqlQuery<Dictionary<string, string>>(ProductSheetQueries.SQL_ORDER_QUANTITY_RESERVED_NOT_COMPLETED_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("ProductCode", productCode))
                .ToDictionaryAsync(
                    row => row["OrderNumber"].ToString(),
                    row => row["CurrentQuantity"].ToString()
                );
            return result;
        }
        
        private async Task<Dictionary<string, string>> GetQuantityReservedByOrderCompleted(int customerId, string productCode)
        {
            Dictionary<string, string> result = await repository.GetSqlQuery<Dictionary<string, string>>(ProductSheetQueries.SQL_ORDER_QUANTITY_RESERVED_COMPLETED_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("ProductCode", productCode))
                .ToDictionaryAsync(
                    row => row["OrderNumber"].ToString(),
                    row => row["CurrentQuantity"].ToString()
                );
            return result;
        }
        
        private async Task<Dictionary<string, string>> GetQuantityReservedByOrderBurstAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            Dictionary<string, string> result = await repository.GetSqlQuery<Dictionary<string, string>>(ProductSheetQueries.SQL_ORDER_QUANTITY_RESERVED_BURST_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("ProductCode", productCode))
                .ToDictionaryAsync(
                    row => row["OrderNumber"].ToString(),
                    row => row["CurrentQuantity"].ToString(),
                    cancellationToken
                );
            return result;
        }
        
        private async Task RetrieveReservedQuantityOrderAsync(int customerId, string orderNumber, string productCode, int quantity, CancellationToken cancellationToken = default)
        {
            var affected = await repository.GetQuery<OrderLine>()
                .Where(ol => ol.CustomerId == customerId
                          && ol.OrderNumber == orderNumber
                          && ol.ProductCode == productCode)
                .ExecuteUpdateAsync(updates => updates
                    .SetProperty(ol => ol.CurrentQuantity, ol => ol.CurrentQuantity - quantity),
                    cancellationToken);

            if (affected == 0)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[customerId]", customerId.ToString(CultureInfo.InvariantCulture) },
                    { "[orderNumber]", orderNumber },
                    { "[productCode]", productCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.OrderLineNotFound, errorParams, cancellationToken);
            }
        }
       
        private async Task<bool> IsOrderStateAuthorizedToPassToIncomplete(string orderNumber, int customerId, CancellationToken ctx)
        {
            Order? order = await orderService.GetOrderByNumberAsync(customerId, orderNumber, ctx);
            var authorizedStatus = new string[] { "10", "116", "101" };
            bool isPickingStarted = await preparationService.IsPickingStartedAsync(customerId, orderNumber, ctx);
            return authorizedStatus.Any(x => x == order?.StateCode) && !isPickingStarted;
        }
        
        private async Task<List<string>> GetQuantityReservedByOrderCompletedAnomalieAsync(int customerId, string productCode, CancellationToken ctx)
        {
            List<string> result = await repository.GetSqlQuery<string>(ProductSheetQueries.SQL_ORDER_QUANTITY_RESERVED_COMPLETED_ANOMALIE_GET,
                new MySqlParameter("CustomerId", customerId), new MySqlParameter("ProductCode", productCode))
                .Select(row => row.ToString())
                .ToListAsync(ctx);
            return result;
        }
        
        private async Task<List<BurstRetailResult>> GetBurstRetailsInBurstAsync(int burstId, string orderNumber, CancellationToken cancellationToken = default)
        {
            var burstRetailEntities = await repository.GetQuery<BurstRetail>()
                .Where(br => br.BurstId == burstId && br.OrderNumber == orderNumber)
                .Select(br => new BurstRetailResult
                {
                    LocationId = br.LocationId,
                    Quantity = br.Quantity,
                    ProductCode = br.ProductCode ?? string.Empty,
                    OrderNumber = br.OrderNumber
                })
                .ToListAsync(cancellationToken);

            return burstRetailEntities;
        }
        
        public async Task<List<BurstRetailResult>> GetBurstGlobalAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<BurstGlobal>()
                .Where(bg => bg.CustomerId == customerId
                          && bg.OrderNumber == orderNumber
                          && (bg.State == 0 || bg.State == 1))
                .GroupBy(bg => new { bg.LocationId, bg.OrderNumber, bg.ProductCode })
                .Select(g => new BurstRetailResult
                {
                    LocationId = g.Key.LocationId ?? 0,
                    OrderNumber = g.Key.OrderNumber,
                    ProductCode = g.Key.ProductCode ?? string.Empty,
                    Quantity = g.Count()
                })
                .ToListAsync(cancellationToken);
        }

        private async Task DeleteBurstRetailDBAsync(int burstId, string orderNumber, CancellationToken cancellationToken = default)
        {
            await repository.GetQuery<BurstRetail>()
                .Where(br => br.BurstId == burstId && br.OrderNumber == orderNumber)
                .ExecuteDeleteAsync(cancellationToken);
        }
        
        private async Task<int> GetBurstRetailsCountAsync(int burstId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<BurstRetail>()
                .CountAsync(br => br.BurstId == burstId, cancellationToken);
        }

        private async Task RemoveLocationReservedQuantityAsync(
            List<int> locationIds,
            Dictionary<int, int> quantityByLocation,
            CancellationToken cancellationToken = default)
        {
            var locations = await repository.GetQuery<Location>()
                .Where(l => locationIds.Contains(l.LocationId))
                .ToListAsync(cancellationToken);

            foreach (var location in locations)
            {
                if (quantityByLocation.TryGetValue(location.LocationId, out var quantity))
                {
                    location.ReservedQuantity = Math.Max(0, location.ReservedQuantity - quantity);
                }
            }

            await repository.UpdateRangeAsync(locations, cancellationToken: cancellationToken);
        }

        private async Task UpdateOrderRetailStateAsync(
             int customerId,
             string orderNumber,
             List<string> productCodes,
             int state,
             int boxPrepare,
             CancellationToken cancellationToken = default)
        {
            var orderLines = await repository.GetQuery<OrderLine>()
                .Where(o => o.CustomerId == customerId
                         && o.OrderNumber == orderNumber
                         && productCodes.Contains(o.ProductCode))
                .ToListAsync(cancellationToken);

            foreach (var orderLine in orderLines)
            {
                orderLine.Preparation = state;
                orderLine.BoxPreparation = boxPrepare;
            }

            await repository.UpdateRangeAsync(orderLines, cancellationToken: cancellationToken);
        }

        public async Task DeleteBurstAsync(int burstId, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            Burst? burst = await repository.GetQuery<Burst>().FirstOrDefaultAsync(b => b.BurstId == burstId, cancellationToken);
            if (burst != null)
            {
                await repository.RemoveAsync(burst, saveChanges, cancellationToken: cancellationToken);
            }
        }


        private async Task<Dictionary<string, int>> GetQuantityInBurstGlobalAsync(int locationId, CancellationToken cancellationToken = default)
        {
            var orders = await repository.GetQuery<BurstGlobal>()
                .Where(bg => bg.LocationId == locationId && bg.State == 0)
                .Select(bg => bg.OrderNumber)
                .ToListAsync(cancellationToken);

            return orders.ToDictionary(orderNumber => orderNumber, _ => 1);
        }
        
        private async Task<Dictionary<string, int>> GetQuantityInBurstAsync(int locationId, CancellationToken cancellationToken = default)
        {
            var result = await (
                from br in repository.GetQuery<BurstRetail>()
                join b in repository.GetQuery<Burst>()
                    on br.BurstId equals b.BurstId
                where br.LocationId == locationId && b.State == "10"
                select new { br.OrderNumber, br.Quantity }
            ).ToListAsync(cancellationToken);

            return result.ToDictionary(x => x.OrderNumber, x => x.Quantity);
        }
        
        public async Task DeleteBurstGlobalAsync(int customerId, string orderNumber, bool saveChanges = true , CancellationToken cancellationToken = default)
        {
            BurstGlobal? burstGlobal = await repository.GetQuery<BurstGlobal>()
                    .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                    .FirstOrDefaultAsync(cancellationToken);
            if (burstGlobal != null)
            {
                await repository.RemoveAsync<BurstGlobal>(burstGlobal, saveChanges, cancellationToken);
            }
        }
        
        private async Task<string> GetProductLotDateAsync(int customerId, string productCode, string productLotCode, CancellationToken cancellationToken = default)
        {
            var expiredDate = await repository.GetQuery<ProductLot>()
                .Where(pl => pl.CustomerId == customerId
                             && pl.ProductCode == productCode
                             && pl.ProductLotCode == productLotCode)
                .Select(pl => pl.ExpiredDate)
                .FirstOrDefaultAsync(cancellationToken);

            return expiredDate.ToShortDateString() ?? string.Empty;
        }
        
        private async Task<List<ItemListResult>> GetLocationsAsync(CancellationToken cancellationToken)
        {
            var results = await repository.GetQuery<LocationType>()
                .OrderBy(x => x.LocationTypeId)
                .Select(x => new ItemListResult
                {
                    Id = x.Code,
                    Label = x.Label
                }).ToListAsync(cancellationToken);

            return results;
        }

        private async Task<List<String>> GetCustomerSectorAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Location>()
                .Where(l => l.CustomerId == customerId && l.Type != "R" && l.Reserve == 0)
                .GroupBy(l => l.Sector)
                .Select(g => g.Key).ToListAsync(cancellationToken);
        }

    }
}
 