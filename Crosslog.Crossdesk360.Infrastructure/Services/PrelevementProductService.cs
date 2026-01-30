using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.LocationChange;
using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.ValidatePrelevementModele;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.CloseBurst;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RowClicked;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class PrelevementProductService(
        IGlobalCustomerRepository repository,
        IPrelevementService prelevementService,
        IProductSheetService productSheetService,
        IReturnService returnService,
        IPreparationAutoService preparationAutoService,
        IGlobalCustomerService globalCustomerService,
        ICustomExceptionService customExceptionService,
        IUserContext userContext
        ) : IPrelevementProductService
    {
        public async Task<ListeModeleRafaleChangeResult?> ListeModeleRafaleChangeAsync(ListeModeleRafaleChangeCommand command, CancellationToken cancellationToken)
        {
            if (!await prelevementService.BurstIsClosedAsync(command.BurstId, cancellationToken))
            {
                int changeCustomerId = await prelevementService.GetBurstCustomerIdAsync(command.BurstId, false, cancellationToken);
                if (changeCustomerId == 0) throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExistOrIncorrectStatus, cancellationToken);

                if (await prelevementService.GetBurstTypeAsync(command.BurstId, cancellationToken) != 3)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstInitiatedInDiffModeOprIsImpossible, cancellationToken);
                }
                SqlBuilder builder = PrelevementProductSqlQueryBuilder.SQL_BURST_MODEL_GET(command.BurstId);
                string sql = builder.ToSql().Replace("`", "", StringComparison.InvariantCulture);
                var pickingResults = await repository.GetSqlQuery<PrelevementProductEFQueryResult>(sql, builder.GetMySqlParams()).ToListAsync(cancellationToken);

                return new ListeModeleRafaleChangeResult
                {
                    Results = pickingResults,
                    ChangeCustomerId = changeCustomerId
                };
            }
            return null;
        }
        public async Task<bool> CloseBurstModelAsync(ListeModeleCloseBurstCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            int warehouseId = customerInfoResults!.WarehouseId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            string state = await prelevementService.GetBurstStateAsync(command.BurstId, cancellationToken);
            if (state == "40")
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.RaidIsClosedOperationImpossible, cancellationToken);
            }
            var pickingResults = await GetBurstModelRetailAsync(command.BurstId, true, cancellationToken);

            foreach (PickingResult picking in pickingResults)
            {
                await AddQuantityPickedBurstAsync(new AddQuantityBurstRequest
                {
                    WarehouseId = warehouseId,
                    CustomerId = customerId,
                    Login = login,
                    ProductVariantQuantity = picking.Quantity - picking.CurrentQuantity,
                    Location = picking.Location,
                    ProductCode = picking.ProductCode,
                    LocationId = picking.LocationId,
                    OrderNumber = picking.OrderNumber,
                }, cancellationToken);

                await AddQuantityPickedToBurstAsync(new AddQuantityBurstRequest
                {
                    BurstId = command.BurstId,
                    ProductCode = picking.ProductCode,
                    ProductVariantQuantity = picking.Quantity - picking.CurrentQuantity,
                    LocationId = picking.LocationId,
                    OrderNumber = picking.OrderNumber,
                    Login = login
                }, cancellationToken);
            }

            string orderNumber = await GetOrderNumberOfBurstModelAsync(command.BurstId, cancellationToken);
            await prelevementService.UpdateOrderDatePreleveAsync(customerId, orderNumber, false, cancellationToken);
            await CloseBurstGlobalAsync(command.BurstId, cancellationToken);
            int sortingLocationId = await GetSortingLocationIdAsync(command.BurstId, orderNumber, cancellationToken);
            if (await OrderIsCompletedAsync(sortingLocationId, cancellationToken))
            {
                string boxNumber = await GetSortingLocationBoxNumberAsync(command.BurstId, orderNumber, cancellationToken);
                await AllocateOrderNumberToBoxAsync(boxNumber, orderNumber, customerId, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> UpdateBurstModelLoginAsync(UpdateBurstModelCommand command, CancellationToken cancellationToken)
        {
            bool teamLeader = userContext.UserRoles.Contains("WarehouseTeamLeader");
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
            if (!teamLeader)
            {
                string? modelLogin = await GetModelLoginAsync(command.BurstModelId, cancellationToken);
                if (!String.IsNullOrEmpty(login) && !String.IsNullOrEmpty(modelLogin) && !login.Equals(modelLogin, StringComparison.OrdinalIgnoreCase))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TemplateIsLockedByUserContactAdmin, cancellationToken);
                }
            }
            await UpdateBurstModelLoginAsync(command.BurstModelId, login, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<List<PickingResult>> GetBurstModelRetailAsync(int burstId, bool close, CancellationToken cancellationToken)
        {
            string filterColumn = close ? "burstretail.BurstId" : "burstretail.BurstModelId";

            var builder = PrelevementProductSqlQueryBuilder.SQL_BURST_MODEL_RETAIL_GET();
            builder.WhereRaw($"{filterColumn} = @BurstId");
            builder.AddParameter("BurstId", burstId);
            builder.WhereRaw("(burstretail.Quantity - burstretail.PickedQuantity) > 0");

            var rows = await repository.GetSqlQuery<BurstModelRetailEFQueryResult>(builder.ToSql(), builder.GetMySqlParams()).ToListAsync(cancellationToken);
            return rows.Adapt<List<PickingResult>>();
        }
        public async Task<bool> ValidatePrelevementModeleAsync(ValidatePrelevementModeleCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            int warehouseId = customerInfoResults!.WarehouseId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            await AddQuantityPickedBurstAsync(new AddQuantityBurstRequest
            {
                WarehouseId = warehouseId,
                CustomerId = customerId,
                ProductVariantQuantity = command.Quantity,
                Login = login,
                OrderNumber = command.OrderNumber,
                ProductCode = command.ProductCode,
                Location = command.Location
            }, cancellationToken);

            await preparationAutoService.AddQuantityPickedSortedToBurstAsync(new AddQuantityPickedSortedToBurstRequestModel
            {
                BurstId = command.BurstId,
                ProductCode = command.ProductCode,
                OrderNumber = command.OrderNumber,
                Quantity = command.Quantity,
                LocationId = command.LocationId,
                Login = login
            }, cancellationToken);
            int sortingLocationId = await GetSortingLocationIdAsync(command.BurstId, command.OrderNumber, cancellationToken);
            await UpdateSortingLocationRetailRemainingQuantityAsync(sortingLocationId, command.ProductCode, command.Quantity, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<LocationMobileResult> LocationChangeAsync(LocationChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            CustomerInfoResult? customerInfoResults = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            int warehouseId = customerInfoResults!.WarehouseId;

            List<LocationMobileResult> locationMobileEntities = await returnService.GetLocationsForProductCodeAsync(customerId, command.ProductCode, true, false, cancellationToken);
            LocationMobileResult? validLocationMobileResult = null;

            foreach (LocationMobileResult locationMobileEntity in locationMobileEntities)
            {
                if (locationMobileEntity.Code != command.Location && (locationMobileEntity.Quantity - locationMobileEntity.ReservedQuantity) >= command.Quantity)
                {
                    validLocationMobileResult = locationMobileEntity;
                    break;
                }
            }
            if (validLocationMobileResult != null)
            {
                string orderNumber = await GetOrderNumberOfBurstModelAsync(command.BurstId, cancellationToken);
                int locationId = await prelevementService.GetLocationIdAsync(warehouseId, command.Location, cancellationToken);

                await RetreiveStockReservedOnlyForLocationAsync(locationId, command.Quantity, cancellationToken);
                await ResetBurstRetailQuantityAsync(command.BurstId, orderNumber, locationId, cancellationToken);
                await AddReservedLocationAsync(validLocationMobileResult.LocationId, command.Quantity, cancellationToken);
                await CreateBurstRetailAsync(new BurstRetailResult
                {
                    BurstId = command.BurstId,
                    CustomerId = customerId,
                    ProductCode = command.ProductCode,
                    LocationId = validLocationMobileResult.LocationId,
                    Quantity = command.Quantity,
                    OrderNumber = orderNumber,
                    BurstModelId = command.BurstModelId
                });
                await repository.SaveChangesAsync(cancellationToken);
                return validLocationMobileResult;
            }
            else
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NoOtherLocAvlForProdQtyOperaionImpossible, cancellationToken);
            }
        }
        private async Task AddQuantityPickedBurstAsync(AddQuantityBurstRequest request, CancellationToken cancellationToken)
        {
            request.LocationId = await prelevementService.GetLocationIdAsync(request.WarehouseId, request.Location, cancellationToken);
            await prelevementService.RetreiveStockReservedForLocationAsync(request.LocationId, request.ProductVariantQuantity, false, cancellationToken);

            if (await prelevementService.GetLocationGlobalQuantityAsync(request.LocationId, cancellationToken) < 1)
            {
                await productSheetService.OpenFreeLocationGlobalAsync(request.LocationId, false, cancellationToken);
            }

            await prelevementService.RemoveQuantityStockAndReservedProductAsync(request.CustomerId, request.ProductCode, request.ProductVariantQuantity, false, cancellationToken);
            int quantityStock = await productSheetService.GetProductQuantityAsync(request.CustomerId, request.ProductCode, cancellationToken);

            await prelevementService.CreateStockEventAsync(new CreateStockEventRequest
            {
                MovementCode = "30",
                Source = request.OrderNumber,
                ProductCode = request.ProductCode,
                StockQuantity = quantityStock,
                MovementStock = request.ProductVariantQuantity,
                Comment = "",
                Login = request.Login,
                Location = request.Location,
                LocationCible = "",
                CustomerId = request.CustomerId,
                SupplierArrivalRetailId = "",
                ProductVariantQuantity = 1,
                SupplierArrivalRetailDate = null
            }, false, cancellationToken);
        }
        private async Task AddQuantityPickedToBurstAsync(AddQuantityBurstRequest request, CancellationToken cancellationToken)
        {
            BurstRetail? burstRetail = await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == request.BurstId
                && x.ProductCode == request.ProductCode
                && x.OrderNumber == request.OrderNumber
                && x.LocationId == request.LocationId).FirstOrDefaultAsync(cancellationToken);

            if (burstRetail != null)
            {
                burstRetail.PickedQuantity = burstRetail.PickedQuantity + request.ProductVariantQuantity;
                burstRetail.PickingTime = DateTime.Now;
                burstRetail.PickingLogin = request.Login;
                await repository.UpdateAsync<BurstRetail>(burstRetail, false, cancellationToken);
            }
        }
        private async Task<string> GetOrderNumberOfBurstModelAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>().Where(x => x.BurstId == burstId).Select(x => x.OrderNumber).FirstOrDefaultAsync(cancellationToken) ?? "";
        }
        private async Task CloseBurstGlobalAsync(int burstId, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x => x.BurstId == burstId).FirstOrDefaultAsync(cancellationToken);
            if (burst != null)
            {
                burst.State = "40";
                burst.FinishedDate = DateTime.Now;
                burst.PickingEnd = DateTime.Now;
                await repository.UpdateAsync<Burst>(burst, false, cancellationToken);
            }
        }
        private async Task<int> GetSortingLocationIdAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x => x.BurstId == burstId
                && x.OrderNumber == orderNumber)
                .Select(x => x.SortingLocationId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<bool> OrderIsCompletedAsync(int sortingLocationId, CancellationToken cancellationToken)
        {
            return !await repository.GetQuery<SortingLocationRetail>()
                .Where(x => x.SortingLocationId == sortingLocationId
                && x.RemainingQuantity > 0).AnyAsync(cancellationToken);
        }
        private async Task<string> GetSortingLocationBoxNumberAsync(int burstId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x => x.BurstId == burstId
                && x.OrderNumber == orderNumber)
                .Select(x => x.BoxNumber)
                .FirstOrDefaultAsync(cancellationToken) ?? "";
        }
        private async Task AllocateOrderNumberToBoxAsync(string boxNumber, string orderNumber, int customerId, CancellationToken cancellationToken)
        {
            OrderBox orderBox = new()
            {
                BoxNumber = boxNumber,
                CustomerId = customerId,
                OrderNumber = orderNumber,
                CreatedDate = DateTime.Now
            };
            await repository.AddAsync<OrderBox>(orderBox, false, cancellationToken);
        }
        private async Task<string?> GetModelLoginAsync(int burstModelId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstModel>()
                .Where(x => x.BurstModelId == burstModelId)
                .Select(x => x.Login)
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task UpdateBurstModelLoginAsync(int burstModelId, string login, CancellationToken cancellationToken)
        {
            BurstModel? burstModel = await repository.GetQuery<BurstModel>()
                .Where(x => x.BurstModelId == burstModelId).FirstOrDefaultAsync(cancellationToken);

            if (burstModel != null)
            {
                burstModel.Login = login;
                await repository.UpdateAsync<BurstModel>(burstModel, false, cancellationToken);
            }
        }
        private async Task RetreiveStockReservedOnlyForLocationAsync(int locationId, int quantity, CancellationToken cancellationToken)
        {
            Location? location = await repository.GetQuery<Location>().Where(x => x.LocationId == locationId).FirstOrDefaultAsync(cancellationToken);
            if (location != null)
            {
                location.ReservedQuantity = location.ReservedQuantity - quantity;
                await repository.UpdateAsync<Location>(location, false, cancellationToken);
            }
        }
        private async Task ResetBurstRetailQuantityAsync(int burstId, string orderNumber, int locationId, CancellationToken cancellationToken)
        {
            BurstRetail? burstRetail = await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == burstId
                && x.OrderNumber == orderNumber
                && x.LocationId == locationId)
                .FirstOrDefaultAsync(cancellationToken);

            if (burstRetail != null)
            {
                burstRetail.Quantity = burstRetail.PickedQuantity;
                await repository.UpdateAsync<BurstRetail>(burstRetail, false, cancellationToken);
            }
        }
        private async Task AddReservedLocationAsync(int locationId, int quantity, CancellationToken cancellationToken)
        {
            Location? location = await repository.GetQuery<Location>().Where(x => x.LocationId == locationId).FirstOrDefaultAsync(cancellationToken);
            if (location != null)
            {
                location.ReservedQuantity = location.ReservedQuantity + quantity;
                await repository.UpdateAsync<Location>(location, false, cancellationToken);
            }
        }
        private async Task CreateBurstRetailAsync(BurstRetailResult burstRetail)
        {
            var sql = PrelevementProductSqlQueryBuilder.SQL_BURST_RETAIL_INSERT;
            var sqlParams = new object[]
            {
                new MySqlParameter("@BurstId", burstRetail.BurstId),
                new MySqlParameter("@ProductCode", burstRetail.ProductCode),
                new MySqlParameter("@LocationId", burstRetail.LocationId),
                new MySqlParameter("@Quantity", burstRetail.Quantity),
                new MySqlParameter("@OrderNumber", burstRetail.OrderNumber),
                new MySqlParameter("@CustomerId", burstRetail.CustomerId),
                new MySqlParameter("@BurstModelId", burstRetail.BurstModelId),
                new MySqlParameter("@PickingBlocked", 0)
            };
            await repository.ExecuteSqlAsync(sql, sqlParams);
        }
        private async Task UpdateSortingLocationRetailRemainingQuantityAsync(int sortingLocationId, string productCode, int quantity, CancellationToken cancellationToken)
        {
            SortingLocationRetail? locationRetail = await repository.GetQuery<SortingLocationRetail>()
                .Where(x => x.SortingLocationId == sortingLocationId
                && x.ProductCode == productCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (locationRetail != null)
            {
                locationRetail.RemainingQuantity = locationRetail.RemainingQuantity - quantity;
                await repository.UpdateAsync<SortingLocationRetail>(locationRetail, false, cancellationToken);
            }
        }
    }
}
