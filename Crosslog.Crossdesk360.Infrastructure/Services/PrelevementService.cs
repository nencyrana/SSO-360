using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Prelevment.GetPrelevementList;
using Crosslog.Crossdesk360.Application.Features.Prelevment.ProductCodeChange;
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
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PrelevementService(
        IGlobalCustomerRepository repository,
        IGlobalCustomerService globalCustomerService,
        IToolsService toolsService,
        IMailService mailService,
        IQuickAccessService quickAccessService,
        ICustomExceptionService customExceptionService,
        IUserContext userContext,
        IProductSheetService productSheetService
        ) : IPrelevementService
    {
        public async Task<PickingPageLoadResult> GetPrelevementList(GetPrelevementListQuery query, CancellationToken cancellationToken)
        {
            if(query.BurstId != 0)
            {
                int customerId = userContext.CustomerId;
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

                if (await IsInventoryOpenAsync(customerId, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.InventoryInProgress, cancellationToken);
                }
                int changeCustomerId = await GetBurstCustomerIdAsync(query.BurstId, false, cancellationToken);
                if(changeCustomerId == 0) throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExistOrIncorrectStatus, cancellationToken);

                if (await BurstIsClosedAsync(query.BurstId, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstAlreadySampled, cancellationToken);
                }
                else
                {
                    int burstType = 2;
                    int actualBurstType = await GetBurstTypeAsync(query.BurstId, cancellationToken);

                    if (actualBurstType == 0)
                    {
                        await UpdateBurstTypeAsync(query.BurstId, burstType, false, cancellationToken);
                    }
                    else if (actualBurstType != burstType)
                    {
                        throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstInitializedInDifferentMode, cancellationToken);
                    }
                    await StartPickingBurstAsync(query.BurstId, login, false, cancellationToken);
                    await repository.SaveChangesAsync(cancellationToken);
                }
                var result = await GetOrdersRetailAsync(query, cancellationToken);
                return new PickingPageLoadResult
                {
                    PickingResults = result.PickingResults,
                    Zones = result.Zones,
                    Sectors = result.Sectors,
                    DicoLocationProduct = result.DicoLocationProduct,
                    DicoLocationReference = result.DicoLocationReference,
                    NextLocation = result.NextLocation,
                    CustomerId = changeCustomerId
                };
            }
            return null;
        }
        public async Task<ProductCodeChangeResult> ProductTextChangedAsync(ProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            if (command.BurstId != 0)
            {
                int customerId = userContext.CustomerId;
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
                int warehouseId = customerInfoResults!.WarehouseId;

                var results = await GetOrdersRetailAsync(new GetPrelevementListQuery { BurstId = command.BurstId}, cancellationToken);

                if (results.DicoLocationProduct.TryGetValue(command.ProductCode, out string? value))
                {
                    command.ProductCode = value;
                }
                string productCodeInternal = await toolsService.GetProductCodeAsync(customerId, command.ProductCode, cancellationToken);
                if (!results.DicoLocationReference.TryGetValue(productCodeInternal, out List<string>? values))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotPartOfBurst, cancellationToken);
                }

                if (results.DicoLocationReference.ContainsKey(productCodeInternal) && values.Count > 1 && string.IsNullOrEmpty(command.Emplacement))
                {
                    return new ProductCodeChangeResult
                    {
                        MessageType = 1
                    };
                }
                else
                {
                    command.Emplacement = string.IsNullOrEmpty(command.Emplacement) ? values[0] : command.Emplacement;
                    PickingResult pickingResult = await GetPickingEntityAsync(productCodeInternal, results, command.Emplacement, cancellationToken);
                    await AddAllQuantityToBurstAsync(new AddQuantityBurstRequest
                    {
                        WarehouseId = warehouseId,
                        CustomerId = customerId,
                        BurstId = command.BurstId,
                        Location = pickingResult.Location,
                        Login = login,
                        ProductCode = pickingResult.ProductCode,
                        ProductVariantQuantity = pickingResult.ProductVariantQuantity
                    }, false, cancellationToken);
                    await repository.SaveChangesAsync(cancellationToken);
                    int msgType = 0;
                    if (!string.IsNullOrEmpty(pickingResult.ProductVariantLabel))
                    {
                        msgType = 2;
                    }
                    else if (pickingResult.CurrentQuantity > 1)
                    {
                        msgType = 3;
                    }
                    pickingResult.CurrentQuantity = 0;
                    string nextLocation = ToolsHelper.GetNextLocationPickingEntity(pickingResult, results.PickingResults);

                    ProductCodeChangeResult result = new ProductCodeChangeResult
                    {
                        NextLocation = nextLocation,
                        MessageType = msgType
                    };
                    return result;
                }
            }
            return new ProductCodeChangeResult { };
        }
        public async Task<Result> CloseBurstAsync(int burstId, bool saveChanges, List<PickingResult>? pickingResults = null, CancellationToken cancellationToken = default)
        {
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            int warehouseId = customerInfoResults.WarehouseId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            if (pickingResults == null)
            {
                SqlBuilder builder = PrelevementSqlQueryBuilder.SQL_GET_PICKING_INFO(burstId);
                string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
                List<PickingInfoEFQueryResult> records = await repository.GetSqlQuery<PickingInfoEFQueryResult>(sql, builder.GetMySqlParams()).ToListAsync(cancellationToken);
                pickingResults = records.Adapt<List<PickingResult>>();
            }

            int burstMode = int.Parse(await globalCustomerService.GetParameterValueAsync(customerId, "mode_prepa_cmd_ramasse", cancellationToken), CultureInfo.InvariantCulture);

            if (burstMode == 2 && await GetBurstStateAsync(burstId, cancellationToken) == "10")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ClosePreSorting, cancellationToken);
            }

            foreach (PickingResult pickingResult in pickingResults)
            {
                if (pickingResult.PickingBlocked > 0)
                {
                    Dictionary<string, string> errorParams = new Dictionary<string, string>
                    {
                        { "{0}", pickingResult.ProductCode }
                    };
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ReplenishmentIsInProgress, errorParams, cancellationToken);
                }
                await AddAllQuantityToBurstAsync(new AddQuantityBurstRequest
                {
                    WarehouseId = warehouseId,
                    CustomerId = customerId,
                    BurstId = burstId,
                    Location = pickingResult.Location,
                    Login = login,
                    ProductCode = pickingResult.ProductCode,
                    ProductVariantQuantity = pickingResult.ProductVariantQuantity
                }, saveChanges, cancellationToken);
            }
            List<string> orderNumbers = await GetOrderNumbersOfBurstAsync(burstId, cancellationToken);
            foreach (string orderNumber in orderNumbers)
            {
                await UpdateOrderDatePreleveAsync(customerId, orderNumber, false, cancellationToken);
            }
            await CloseBurstAsync(burstId, cancellationToken);
            var temporarypacks = await GetTemporaryPacksAsync(burstId, cancellationToken);
            var temporarypacksIds = temporarypacks.Select(x=>x.TemporaryPackId).ToList();
            var temporarypackretails = await GetTemporaryPackRetailsAsync(temporarypacksIds, cancellationToken);

            foreach (TemporaryPack temporarypack in temporarypacks)
            {
                foreach (TemporaryPackRetail temporarypackretail in temporarypackretails)
                {
                    decimal? productWeight = await GetProductWeightAsync(customerId, temporarypackretail.ProductCode??"", cancellationToken);
                    if (productWeight == 0)
                    {
                        temporarypack.Weight = null;
                        break;
                    }
                    temporarypack.Weight += productWeight * temporarypackretail.Quantity;
                }
                await UpdateTemporaryPackParametersAsync(temporarypack.TemporaryPackId, temporarypack.Weight, temporarypack.MasterPackId, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        public async Task<bool> BurstIsClosedAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId && x.State == "40").AnyAsync(cancellationToken);
        }
        public async Task<int> GetBurstTypeAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).Select(x=>x.Type).FirstOrDefaultAsync(cancellationToken)?? 0;
        }
        public async Task UpdateBurstTypeAsync(int burstId, int burstType, bool saveChanges, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
            if(burst != null)
            {
                burst.Type = burstType;
                await repository.UpdateAsync(burst, saveChanges, cancellationToken);
            }
        }
        public async Task StartPickingBurstAsync(int burstId, string login, bool saveChanges, CancellationToken cancellationToken)
        {
            string state = await GetBurstStateAsync(burstId, cancellationToken);
            if (state == "10")
            {
                Burst? burst = await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
                if (burst != null)
                {
                    burst.State = state;
                    burst.PickingStart = DateTime.Now;
                    burst.PickingLogin = login;
                    await repository.UpdateAsync(burst, saveChanges, cancellationToken);
                }
            }
        }
        private async Task<PickingPageLoadResult> GetOrdersRetailAsync(GetPrelevementListQuery query, CancellationToken cancellationToken)
        {
            SqlBuilder builder = PrelevementSqlQueryBuilder.SQL_GET_PICKING_INFO(query.BurstId);
            string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            List<PickingInfoEFQueryResult> pickingResults = await repository.GetSqlQuery<PickingInfoEFQueryResult>
                                                                            (sql, builder.GetMySqlParams()).ToListAsync(cancellationToken);

            var adaptResult = pickingResults.Adapt<List<PickingResult>>();
            var copyAdapt = adaptResult;
            foreach (PickingResult item in adaptResult)
            {
                item.IsInLot = item.LotManaged == 1;
                if (!string.IsNullOrEmpty(item.PickingOrder))
                {
                    item.PickingOrder = $"{long.Parse(item.PickingOrder, CultureInfo.InvariantCulture).ToString("00000000000", CultureInfo.InvariantCulture)}_{item.Location}";
                }
                else
                {
                    item.PickingOrder = $"00000000000_{item.Location}";
                }
            }
            adaptResult = await GetOrdersRetailAsync(query.BurstId, adaptResult, cancellationToken);

            if (adaptResult.Count == 0)
            {
                await CloseBurstAsync(query.BurstId, false, copyAdapt, cancellationToken);
            }

            List<GetZoneResult> zones = await quickAccessService.GetZonesCacheAsync(cancellationToken);
            var fileteredZones = adaptResult
                .Select(x => x.Zone).Distinct()
                .Select(zoneId =>
                {
                    var matchedZone = zones.FirstOrDefault(z => z.ZoneId.ToString(CultureInfo.InvariantCulture) == zoneId);
                    if (matchedZone != null)
                    {
                        return new GetZoneResult
                        {
                            ZoneId = matchedZone.ZoneId,
                            Label = matchedZone.Label
                        };
                    }
                    return null;
                }).Where(z => z != null).ToList();

            var filteredPickingResult = string.IsNullOrEmpty(query.Zone) ? adaptResult : adaptResult.Where(x=>x.Zone == query.Zone).ToList();
            var sectors = filteredPickingResult.Select(x => x.Sector).Distinct().Select(sector => new { SectorId = sector, Label = sector }).ToList();

            if (!string.IsNullOrEmpty(query.Sector))
            {
                filteredPickingResult = filteredPickingResult.Where(x => x.Sector == query.Sector).ToList();
            }

            var dicoLocationReference = new Dictionary<string, List<string>>();

            foreach (PickingResult pickingEntity in filteredPickingResult)
            {
                if (!dicoLocationReference.TryGetValue(pickingEntity.ProductCode, out List<string>? value))
                {
                    value = new List<string>();
                    dicoLocationReference.Add(pickingEntity.ProductCode, value);
                }

                value.Add(pickingEntity.Location);
            }

            var dicoLocationProduct = new Dictionary<string, string>();
            foreach (var pickingEntity in filteredPickingResult.Where(x => !dicoLocationProduct.ContainsKey(x.Location)))
            {
                dicoLocationProduct.Add(pickingEntity.Location, pickingEntity.ProductCode);
            }

            return new PickingPageLoadResult
            {
                PickingResults = filteredPickingResult.OrderBy(x => x.PickingOrder).ToList(),
                Zones = fileteredZones,
                Sectors = sectors.Select(s => new GeSectorResult
                {
                    SectorId = int.TryParse(s.SectorId, out int id) ? id : 0,
                    Label = s.Label
                }).ToList(),
                DicoLocationReference = dicoLocationReference,
                DicoLocationProduct = dicoLocationProduct,
                NextLocation = filteredPickingResult.FirstOrDefault()?.Location ?? string.Empty
            };
        }
        private async Task<List<PickingResult>> GetOrdersRetailAsync(int burstId, List<PickingResult> pickingResults,  CancellationToken cancellationToken)
        {
            List<PickingResult> newPickingResult = new List<PickingResult>();
            var pickingResultsRefreshed = await GetProductsOfBurstUpdatedAsync(burstId, cancellationToken);

            foreach (PickingResult pickingEntity in pickingResults)
            {
                PickingResult? pickingEntityRefreshed = pickingResultsRefreshed.FirstOrDefault(x => x.ProductCode == pickingEntity.ProductCode 
                && x.LocationId == pickingEntity.LocationId && x.PickingBlocked == pickingEntity.PickingBlocked);
                if (pickingEntityRefreshed != null)
                {
                    pickingEntity.Quantity = pickingEntityRefreshed.Quantity;
                    pickingEntity.CurrentQuantity = pickingEntityRefreshed.CurrentQuantity;
                    if (pickingEntityRefreshed.PickingBlocked > 0)
                    {
                        pickingEntity.Location = "REAPPRO EN COURS";
                    }
                    else
                    {
                        pickingEntity.Location = pickingEntityRefreshed.Location;
                    }
                    newPickingResult.Add(pickingEntity);
                }
            }
            return newPickingResult;
        }
        private async Task<List<PickingResult>> GetProductsOfBurstUpdatedAsync(int burstId, CancellationToken cancellationToken)
        {
            SqlBuilder builder = PrelevementSqlQueryBuilder.SQL_GET_PICKING_INFO_UPDATED(burstId);
            string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
            List<PickingInfoUpdatedEFQueryResult> pickingResults = await repository.GetSqlQuery<PickingInfoUpdatedEFQueryResult>
                                                                            (sql, builder.GetMySqlParams()).ToListAsync(cancellationToken);
            return pickingResults.Adapt<List<PickingResult>>();
        }
        private async Task CloseBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x => x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
            if (burst != null)
            {
                burst.State = "40";
                burst.FinishedDate = DateTime.Now;
                burst.PickingEnd = DateTime.Now;
                await repository.UpdateAsync(burst, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task AddAllQuantityToBurstAsync(AddQuantityBurstRequest request, bool saveChanges, CancellationToken cancellationToken)
        {
            int locationId = await GetLocationIdAsync(request.WarehouseId, request.Location, cancellationToken);
            int quantity = await GetAllQuantityPickedToBurstAsync(request.BurstId, request.ProductCode, locationId, cancellationToken);

            if(quantity > 0)
            {
                await RetreiveStockReservedForLocationAsync(locationId, quantity, saveChanges, cancellationToken);
                await ManageRestockAsync(request.CustomerId, request.ProductCode, saveChanges, cancellationToken);

                int globalQuantity = await GetLocationGlobalQuantityAsync(locationId, cancellationToken);

                if (globalQuantity < 0)
                {
                    var mailRequest = new MailRequest
                    {
                        FromEmail = "emergency@crosslog.com",
                        ToEmails = ["jeremy.pichot@crosslog.com"],
                        Subject = $"Erreur critique quantité négative rafale :{request.BurstId}",
                        Body = "",
                        Attachments = []
                    };
                    await mailService.SendEmailAsync(mailRequest);
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContactCrossLogSupport, cancellationToken);
                }

                if (globalQuantity < 1)
                {
                    await productSheetService.OpenFreeLocationGlobalAsync(locationId, false, cancellationToken);
                }

                await RemoveQuantityStockAndReservedProductAsync(request.CustomerId, request.ProductCode, quantity, saveChanges, cancellationToken);
                int quantityStock = await productSheetService.GetProductQuantityAsync(request.CustomerId, request.ProductCode, cancellationToken);

                request.ProductVariantQuantity = request.ProductVariantQuantity == 0 ? 1 : request.ProductVariantQuantity;

                await CreateStockEventAsync(new CreateStockEventRequest
                {
                    MovementCode = "30",
                    Source = "BUR¤" + request.BurstId,
                    ProductCode = request.ProductCode,
                    StockQuantity = quantityStock,
                    MovementStock = quantity,
                    Comment = "",
                    Login = request.Login,
                    Location = request.Location,
                    LocationCible = "",
                    CustomerId = request.CustomerId,
                    SupplierArrivalRetailId = "",
                    ProductVariantQuantity = request.ProductVariantQuantity,
                    SupplierArrivalRetailDate = null
                }, saveChanges, cancellationToken);
                await AddAllQuantityPickedToBurstAsync(new AddQuantityPickedToBurstRequest
                {
                    BurstId = request.BurstId,
                    ProductCode = request.ProductCode,
                    LocationId = locationId,
                    Login = request.Login
                }, cancellationToken);

            }
        }
        public async Task<string> GetBurstStateAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId).Select(x=>x.State).FirstOrDefaultAsync(cancellationToken) ?? "";
        }
        public async Task<int> GetLocationIdAsync(int warehouseId, string location, CancellationToken cancellationToken)
        => await repository.GetQuery<Location>()
                .Where(x => x.WarehouseId == warehouseId && x.Code == location)
                .Select(x => x.LocationId)
                .FirstOrDefaultAsync(cancellationToken);

        private async Task<int> GetAllQuantityPickedToBurstAsync(int burstId, string productCode, int locationId, CancellationToken cancellationToken)
        => await repository.GetQuery<BurstRetail>().
                Where(x => x.ProductCode == productCode
                && x.BurstId == burstId
                && x.LocationId == locationId).Select(x => new { x.Quantity, x.PickedQuantity })
                .GroupBy(x => 1)
                .Select(a => a.Sum(b => b.Quantity) - a.Sum(b => b.PickedQuantity))
                .FirstOrDefaultAsync(cancellationToken);
        public async Task RetreiveStockReservedForLocationAsync(int locationId, int quantity, bool saveChanges, CancellationToken cancellationToken)
        {
            Location? location = await repository.GetQuery<Location>().Where(x=>x.LocationId == locationId).FirstOrDefaultAsync(cancellationToken);
            if(location != null)
            {
                location.ReservedQuantity = location.ReservedQuantity - quantity;
                location.Quantity = location.Quantity - quantity;
                location.Full = 0;
                await repository.UpdateAsync<Location>(location, saveChanges, cancellationToken: cancellationToken);
            }
        }
        public async Task ManageRestockAsync(int customerId, string productCode, bool saveChanges, CancellationToken cancellationToken)
        {
            int seuilRestock = await GetSeuilRestockAsync(customerId, productCode, cancellationToken);
            if (seuilRestock > 0 && !await ActiveRestockAsync(customerId, productCode, cancellationToken))
            {
                int quantityPicking = await GetQuantityPickingAsync(customerId, productCode, cancellationToken);
                int quantityReserved = await GetReservedQuantityAsync(customerId, productCode, cancellationToken);

                if (quantityPicking - quantityReserved <= seuilRestock)
                {
                    int quantityReserve = await GetQuantityReserveAsync(customerId, productCode, cancellationToken);
                    if (quantityReserve > 0)
                    {
                        var customer = await repository.GetQuery<Customer>()
                                    .Where(c => c.CustomerId == customerId)
                                    .Select(c => new { c.WarehouseId, c.Code })
                                    .FirstOrDefaultAsync(cancellationToken);
                        await CreateRestockAsync(customer.WarehouseId, customerId, productCode, saveChanges, cancellationToken);
                        string phoneStockManager = await globalCustomerService.GetParameterValueAsync(customerId, "phone_stock_manager", cancellationToken);
                        if (!string.IsNullOrEmpty(phoneStockManager))
                        {
                            int restockCount = await GetPendingRestockCountAsync(customerId, cancellationToken);
                            //Sms.Send("Reappro " + customer.Code, phoneStockManager, restockCount.ToString() + " réapprosionnements sont en attentes");

                        }
                    }
                }
            }
        }
        public async Task<int> GetLocationGlobalQuantityAsync(int locationId, CancellationToken cancellationToken)
        => await repository.GetQuery<Location>().Where(x=>x.LocationId == locationId).Select(x=>x.Quantity).FirstOrDefaultAsync(cancellationToken);

        public async Task RemoveQuantityStockAndReservedProductAsync(int customerId, string productCode, int quantity, bool saveChanges, CancellationToken cancellationToken)
        {
            var product = await repository.GetQuery<Product>().Where(x=>x.CustomerId == customerId && x.ProductCode == productCode).FirstOrDefaultAsync(cancellationToken);
            if(product != null)
            {
                product.Quantity = product.Quantity - quantity;
                product.ReservedQuantity = product.ReservedQuantity - quantity;
                product.LastPickingDate = DateTime.Now;
                await repository.UpdateAsync<Product>(product, saveChanges, cancellationToken: cancellationToken);
            }
        }
        public async Task CreateStockEventAsync(CreateStockEventRequest request, bool saveChanges, CancellationToken cancellationToken)
        {
            StockEvent stockEvent = new()
            {
                MovementCode = request.MovementCode,
                ProductCode = request.ProductCode,
                Date = DateTime.Today,
                Time = TimeSpan.Parse(DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
                Login = request.Login,
                QuantityStock = request.StockQuantity,
                QuantityMovement = request.MovementStock,
                Comment = request.Comment,
                LocationNumber = request.Location,
                LocationNumberTarget = request.LocationCible,
                MovementId = request.Source,
                CustomerId = request.CustomerId,
                SupplierArrivalRetailId = request.SupplierArrivalRetailId,
                QuantityVariant = request.ProductVariantQuantity,
                SupplierArrivalRetailDate = request.SupplierArrivalRetailDate
            };
            await repository.AddAsync(stockEvent, saveChanges, cancellationToken: cancellationToken);
        }
        private async Task AddAllQuantityPickedToBurstAsync(AddQuantityPickedToBurstRequest request, CancellationToken cancellationToken)
        {
            List<BurstRetail>? burstRetails = await repository.GetQuery<BurstRetail>().
                Where(x=>x.BurstId == request.BurstId 
                && x.ProductCode == request.ProductCode 
                && x.LocationId == request.LocationId).ToListAsync(cancellationToken);
            if (burstRetails?.Count > 0)
            {
                foreach (var item in burstRetails)
                {
                    item.PickedQuantity = item.Quantity;
                    item.PickingTime = DateTime.Now;
                    item.PickingLogin = request.Login;
                }
                await repository.UpdateRangeAsync(burstRetails, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task<int> GetSeuilRestockAsync(int customerId, string productCode, CancellationToken cancellationToken)
        => await repository.GetQuery<Product>()
                .Where(x=>x.CustomerId == customerId && 
                x.ProductCode == productCode)
                .Select(x=>x.ResupplyThreshold)
                .FirstOrDefaultAsync(cancellationToken);
        private async Task<bool> ActiveRestockAsync(int customerId, string productCode, CancellationToken cancellationToken)
         => await repository.GetQuery<Restock>()
                .Where(x=>x.ProductCode == productCode 
                && x.CustomerId == customerId 
                && x.State == 0).Select(x=>x.RestockId)
                .FirstOrDefaultAsync(cancellationToken) > 0;

        private async Task<int> GetQuantityPickingAsync(int customerId, string productCode, CancellationToken cancellationToken)
        => await repository.GetQuery<Location>()
                .Where(x=>x.CustomerId == customerId 
                && x.ProductCode == productCode 
                && x.Reserve == 0).Select(x=> new {x.Quantity})
                .Select(x=>x.Quantity).FirstOrDefaultAsync(cancellationToken);
        private async Task<int> GetReservedQuantityAsync(int customerId, string productCode, CancellationToken cancellationToken)
        => await repository.GetQuery<Location>()
                .Where(x => x.CustomerId == customerId
                && x.ProductCode == productCode
                && x.Reserve == 0).Select(x => new { x.ReservedQuantity })
                .Select(x => x.ReservedQuantity).FirstOrDefaultAsync(cancellationToken);
        private async Task<int> GetQuantityReserveAsync(int customerId, string productCode, CancellationToken cancellationToken)
        => await repository.GetQuery<Location>()
                .Where(x => x.CustomerId == customerId
                && x.ProductCode == productCode
                && x.Reserve == 1).Select(x => new { x.Quantity })
                .Select(x => x.Quantity).FirstOrDefaultAsync(cancellationToken);
        private async Task CreateRestockAsync(int warehouseId, int customerId, string productCode, bool saveChanges, CancellationToken cancellationToken)
        {
            var restock = new Restock
            {
                CustomerId = customerId,
                WarehouseId = warehouseId,
                ProductCode = productCode,
                //State = 0,
                CreatedDate = DateTime.UtcNow
            };

            await repository.AddAsync(restock, saveChanges, cancellationToken: cancellationToken);
        }
        public async Task<int> GetPendingRestockCountAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Restock>()
                .Where(x => x.CustomerId == customerId && x.State == 0)
                .CountAsync(cancellationToken);
        }
        private async Task<List<string>> GetOrderNumbersOfBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x=>x.BurstId == burstId).Select(x=>x.OrderNumber).Distinct().ToListAsync(cancellationToken);
        }
        public async Task UpdateOrderDatePreleveAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken)
        {
            Order? order = await repository.GetQuery<Order>().Where(x=>x.CustomerId == customerId && x.OrderNumber == orderNumber).FirstOrDefaultAsync(cancellationToken);
            if (order != null)
            {
                order.PickingDate = DateTime.Now;
                await repository.UpdateAsync(order, saveChanges, cancellationToken: cancellationToken);
            }
        }
        private async Task<List<TemporaryPack>> GetTemporaryPacksAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<TemporaryPack>()
                .Where(tp => tp.BurstId == burstId)
                .ToListAsync(cancellationToken);
        }
        private async Task<List<TemporaryPackRetail>> GetTemporaryPackRetailsAsync(List<int> temporaryPacksIds, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<TemporaryPackRetail>()
                .Where(x => temporaryPacksIds.Contains(x.TemporaryPackId))
                .ToListAsync(cancellationToken);
        }
        private async Task<decimal?> GetProductWeightAsync(int customerId, string productCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Product>()
                .Where(x => x.CustomerId == customerId && x.ProductCode == productCode)
                .Select(x => x.CalculatedWeight)
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task UpdateTemporaryPackParametersAsync(int temporaryPackId, decimal? weight, int? masterPackId, CancellationToken cancellationToken)
        {
            var temporaryPack = await repository.GetQuery<TemporaryPack>()
                .Where(x => x.TemporaryPackId == temporaryPackId)
                .FirstOrDefaultAsync(cancellationToken);

            if (temporaryPack != null)
            {
                temporaryPack.Weight = weight;
                temporaryPack.MasterPackId = masterPackId;
                await repository.UpdateAsync(temporaryPack, saveChanges: false, cancellationToken: cancellationToken);
            }
        }
        private async Task<PickingResult> GetPickingEntityAsync(string productCode, PickingPageLoadResult pageLoadResult, string emplacement, CancellationToken cancellationToken)
        {
            pageLoadResult.PickingResults.ForEach(x =>
            {
                x.PickedVariants?.Clear();
                x.AvailableVariants?.Clear();
            });
            var result = pageLoadResult.PickingResults
                .FirstOrDefault(x =>
                    (x.ProductCode == productCode ||
                     x.BarCode == productCode ||
                     x.ExternalCode == productCode ||
                     x.BarCodeInternal == productCode) &&
                    x.Location == emplacement &&
                    x.PickingBlocked == 0);
            if(result != null) return result;
            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotorNoLongerPartOfBurst, cancellationToken);
        }
        
        private async Task<bool> IsInventoryOpenAsync(int customerId, CancellationToken cancellationToken)
        => await repository.GetQuery<Inventory>()
                .Where(x=>x.CustomerId == customerId && x.State == 0)
                .Select(x=>x.InventoryId).AnyAsync(cancellationToken);

        public async Task<int> GetBurstCustomerIdAsync(int burstId, bool picked, CancellationToken cancellationToken)
        => await repository.GetQuery<Burst>()
                .Where(x=>x.BurstId == burstId && (!picked || x.State == "40"))
                .Select(x=>x.CustomerId)
                .FirstOrDefaultAsync(cancellationToken);
    }
}
