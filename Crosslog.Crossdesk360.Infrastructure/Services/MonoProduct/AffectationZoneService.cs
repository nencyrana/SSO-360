using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneProductCodeChange;
using Crosslog.Crossdesk360.Application.SqlQueryBuilders;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Infrastructure.Utilities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services.MonoProduct
{
    public class AffectationZoneService(
        IGlobalCustomerRepository repository,
        ICustomExceptionService customExceptionService
        ) : IAffectationZoneService
    {
        public async Task<List<ZoneResult>> ProductTextChangeAsync(ZoneProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            OrderMonoRetailRequest request = new OrderMonoRetailRequest
            {
                WarehouseId = command.WarehouseId,
                ProductCode = command.ProductCode,
                PreparationZoneId = null,
                ExceptOrderNumbers = null
            };
            BurstGlobalResult? burstGlobal = await GetOrderMonoRetailAsync(request, cancellationToken);
            if (burstGlobal != null)
            {
                if (!await OrderHaveAnotherProductAsync(burstGlobal.CustomerId, burstGlobal.BurstGlobalId, burstGlobal.OrderNumber, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductMustPlacedInSingleProductArea, cancellationToken);
                }
                return await GetPreparationZoneValidAsync(command.WarehouseId, burstGlobal.BurstGlobalGroupId, cancellationToken);
            }
            throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotPartOfList, cancellationToken);
        }
        public async Task<bool> ZoneTextChangeAsync(ZoneTextChangeCommand command, CancellationToken cancellationToken)
        {
            var request = new OrderMonoRetailRequest
            {
                WarehouseId = command.WarehouseId,
                ProductCode = command.ProductCode,
                PreparationZoneId = null,
                ExceptOrderNumbers = null
            };

            var burstGlobal = await GetOrderMonoRetailAsync(request, cancellationToken);

            await ValidateBurstGlobalAsync(burstGlobal, cancellationToken);

            int preparationZoneId = await GetPreparationZoneIdAsync(command.Zone, cancellationToken);
            if (preparationZoneId == 0)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AreaDoesNotExist, cancellationToken);

            var prepZone = await GetPreparationZoneAsync(preparationZoneId, cancellationToken);

            await ValidateZoneAsync(prepZone, burstGlobal.BurstGlobalGroupId, cancellationToken);

            if (prepZone?.BurstGlobalGroupId == 0)
                await AffectBurstGlobalGroupToPreparationZoneAsync(command.Zone, burstGlobal.BurstGlobalGroupId, cancellationToken);

            await AffectPreparationZoneToBurstGlobalAsync(burstGlobal.BurstGlobalId, preparationZoneId, cancellationToken);

            await HandleZoneCompletionAsync(burstGlobal, prepZone, preparationZoneId, cancellationToken);

            await repository.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<BurstGlobalResult> GetOrderMonoRetailAsync(OrderMonoRetailRequest request, CancellationToken cancellationToken)
        {
            var additionalWhere = PreparationHelper.BuildAdditionalConditions(request.PreparationZoneId, request.ExceptOrderNumbers);
            var template = CompositeFormat.Parse(MonoProductSqlQueryBuilder.SQL_ORDER_MONO_PRODUCT_GET);
            var sqlQuery = string.Format(CultureInfo.InvariantCulture, template, additionalWhere);

            var sqlParams = new List<MySqlParameter>
            {
                new MySqlParameter("@WarehouseId", request.WarehouseId),
                new MySqlParameter("@ProductCode", request.ProductCode)
            };
            if (request.PreparationZoneId.HasValue)
                sqlParams.Add(new MySqlParameter("@PreparationZoneId", request.PreparationZoneId.Value));

            if (request.ExceptOrderNumbers != null)
            {
                for (int i = 0; i < request.ExceptOrderNumbers.Count; i++)
                    sqlParams.Add(new MySqlParameter($"@Order{i}", request.ExceptOrderNumbers[i]));
            }
            var burstGlobal = await repository.GetSqlQuery<MonoProductEFQueryResult>(sqlQuery, sqlParams.ToArray()).FirstOrDefaultAsync(cancellationToken);
            return burstGlobal.Adapt<BurstGlobalResult>();
        }
        private async Task<bool> OrderHaveAnotherProductAsync(int customerId, int burstGlobalId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>()
                .Where(x=>x.CustomerId == customerId 
                && x.OrderNumber == orderNumber
                && x.BurstGlobalId != burstGlobalId
                && (x.State == 0 || x.State == 1))
                .Select(x=>x.BurstGlobalId).AnyAsync(cancellationToken);
        }
        private async Task<List<ZoneResult>> GetPreparationZoneValidAsync(int warehouseId, int burstGlobalGroupId, CancellationToken cancellationToken)
        {
            List<string>? codes = await repository.GetQuery<PreparationZone>()
                .Where(x=>x.WarehouseId == warehouseId
                && (x.State == 0 || x.State == 1 || x.State == 2)
                && (x.BurstGlobalGroupId != null || x.BurstGlobalGroupId == burstGlobalGroupId))
                .OrderBy(x=>x.Code)
                .Select(x=>x.Code).ToListAsync(cancellationToken);

            return codes
                    .Select((code, index) => new { code, index })
                    .GroupBy(x => x.index / 5)
                    .Select(g =>
                    {
                        var lst = g.Select(x => x.code).ToList();
                        return new ZoneResult
                        {
                            Zone1 = lst.ElementAtOrDefault(0),
                            Zone2 = lst.ElementAtOrDefault(1),
                            Zone3 = lst.ElementAtOrDefault(2),
                            Zone4 = lst.ElementAtOrDefault(3),
                            Zone5 = lst.ElementAtOrDefault(4)
                        };
                    })
                    .ToList();
        }
        private async Task<bool> HaveProductSearchAsync(int? customerId, string? orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<ProductSearch>()
                .Where(x=>x.CustomerId == customerId
                && x.OrderNumber == orderNumber
                && (x.State == 0 || x.State == 1))
                .Select(x=>x.ProductSearchId).AnyAsync(cancellationToken);
        }
        private async Task<int> GetPreparationZoneIdAsync(string zone, CancellationToken cancellationToken)
        {
            int preparationZoneId = await repository.GetQuery<PreparationZone>()
                .Where(x=>x.Code == zone)
                .Select(x=>x.PreparationZoneId).FirstOrDefaultAsync(cancellationToken);
            return preparationZoneId != 0 ? preparationZoneId : 0;
        }
        private async Task<PreparationZone?> GetPreparationZoneAsync(int preparationZoneId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<PreparationZone>().Where(x=>x.PreparationZoneId == preparationZoneId).FirstOrDefaultAsync(cancellationToken)?? null;
        }
        private async Task AffectBurstGlobalGroupToPreparationZoneAsync(string zone, int burstGlobalGroupId, CancellationToken cancellationToken)
        {
            PreparationZone? preparationZone = await repository.GetQuery<PreparationZone>()
                .Where(x=>x.Code == zone).FirstOrDefaultAsync(cancellationToken);
            if(preparationZone != null)
            {
                preparationZone.BurstGlobalGroupId = burstGlobalGroupId;
                await repository.UpdateAsync<PreparationZone>(preparationZone, saveChanges: false, cancellationToken);
            }
        }
        private async Task AffectPreparationZoneToBurstGlobalAsync(int burstGlobalId, int preparationZoneId, CancellationToken cancellationToken)
        {
            BurstGlobal? burstGlobal = await repository.GetQuery<BurstGlobal>()
                .Where(x => x.BurstGlobalId == burstGlobalId).FirstOrDefaultAsync(cancellationToken);
            if (burstGlobal != null)
            {
                burstGlobal.PreparationZoneId = preparationZoneId;
                await repository.UpdateAsync<BurstGlobal>(burstGlobal, saveChanges: false, cancellationToken);
            }
        }
        private async Task<bool> OrderZoneIsCompletedAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>()
                .Where(x => x.CustomerId == customerId
                && x.OrderNumber == orderNumber
                && x.PreparationZoneId == null
                && (x.State == 0 || x.State == 1))
                .Select(x => x.BurstGlobalId).AnyAsync(cancellationToken);
        }
        private async Task UpdatePreparationZoneStateAsync(int? preparationZoneId, int state, CancellationToken cancellationToken)
        {
            PreparationZone? preparationZone = await repository.GetQuery<PreparationZone>()
                .Where(x => x.PreparationZoneId == preparationZoneId).FirstOrDefaultAsync(cancellationToken);
            if (preparationZone != null)
            {
                preparationZone.State = state;
                preparationZone.UpdatedDate = DateTime.Now;
                await repository.UpdateAsync<PreparationZone>(preparationZone, saveChanges: false, cancellationToken);
            }
        }
        private async Task<List<int?>> GetPreparationZoneOfOrderAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>()
                .Where(x=>x.OrderNumber == orderNumber 
                && x.CustomerId == customerId
                && x.PreparationZoneId != null)
                .Select(x=>x.PreparationZoneId)
                .ToListAsync(cancellationToken);
        }
        private async Task<List<BurstGlobal>> GetOrderMonoRetailOfPreparationZoneAsync(int? preparationZoneId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstGlobal>().Where(x=>x.PreparationZoneId == preparationZoneId).ToListAsync(cancellationToken);
        }
        private async Task ValidateZoneAsync(PreparationZone? zoneEntity, int burstGlobalGroupId, CancellationToken cancellationToken)
        {
            if (zoneEntity?.BurstGlobalGroupId != 0 && zoneEntity?.BurstGlobalGroupId != burstGlobalGroupId)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AreaIsAssignedToAnotherPreparationSet, cancellationToken);

            if (zoneEntity.State > 2)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductLoadingIsClosedInThisArea, cancellationToken);
        }
        private async Task ValidateBurstGlobalAsync(BurstGlobalResult? burstGlobal, CancellationToken cancellationToken)
        {
            if (burstGlobal?.ProcessType < 3)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotToBeAssignedToSpecificArea, cancellationToken);

            if (burstGlobal == null)
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ProductIsNotPartOfList, cancellationToken);

            if (await HaveProductSearchAsync(burstGlobal.CustomerId, burstGlobal.OrderNumber, cancellationToken))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ImpossibleToAssignThisProductToZone, cancellationToken);
        }
        private async Task HandleZoneCompletionAsync(BurstGlobalResult burstGlobal, PreparationZone? zoneEntity, int preparationZoneId, CancellationToken cancellationToken)
        {
            bool completed = await OrderZoneIsCompletedAsync(burstGlobal.CustomerId, burstGlobal.OrderNumber, cancellationToken);

            if (!completed)
            {
                await UpdatePreparationZoneStateAsync(preparationZoneId, 2, cancellationToken);
                return;
            }

            if (zoneEntity?.BurstGlobalGroupId == 0)
                await UpdatePreparationZoneStateAsync(preparationZoneId, 1, cancellationToken);

            List<int?> prepZones = await GetPreparationZoneOfOrderAsync(burstGlobal.CustomerId, burstGlobal.OrderNumber, cancellationToken);

            foreach (var zoneId in prepZones)
            {
                var burstGlobals = await GetOrderMonoRetailOfPreparationZoneAsync(zoneId, cancellationToken);
                bool zoneDone = await AllZonesCompletedAsync(burstGlobals, cancellationToken);

                if (zoneDone)
                    await UpdatePreparationZoneStateAsync(zoneId, 1, cancellationToken);
            }
        }
        private async Task<bool> AllZonesCompletedAsync(List<BurstGlobal> burstGlobals, CancellationToken ct)
        {
            foreach (var item in burstGlobals)
            {
                if (!await OrderZoneIsCompletedAsync(item.CustomerId, item.OrderNumber, ct))
                    return false;
            }
            return true;
        }
    }
}
