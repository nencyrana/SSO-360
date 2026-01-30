using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.BacTextChange;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.RafaleTextChange;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Models.CarrierPlateform;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services.TriRamasseServices
{
    public class AffectationBacService(
        IGlobalCustomerRepository repository,
        IPrelevementService prelevementService,
        ICustomExceptionService customExceptionService,
        IUserContext userContext
        ) : IAffectationBacService
    {
        public async Task<RafaleTextChangeResult?> RafaleTextChangeAsync(RafaleTextChangeQuery query, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            int changeCustomerId = await prelevementService.GetBurstCustomerIdAsync(query.Rafale, false, cancellationToken);
            if (changeCustomerId == 0) throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExistOrIncorrectStatus, cancellationToken);

            if(await BurstExistAsync(query.Rafale, customerId, cancellationToken))
            {
                int actualBurstType = await prelevementService.GetBurstTypeAsync(query.Rafale, cancellationToken);
                if (actualBurstType != query.BurstType)
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstInitiatedInDiffModeOprIsImpossible, cancellationToken);
                }
                return new RafaleTextChangeResult { ChangeCustomerId = changeCustomerId };
            }
            return null;
        }
        public async Task<bool> BacTextChangeAsync(BacTextChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            AllocateLocationToBoxRequest allocateRequest = new()
            {
                BurstId = command.BurstId,
                CustomerId = customerId,
                Bac = command.Bac,
                Emplacement = command.Emplacement,
                GenerateModel = false
            };
            if (await AllocateLocationToBoxAsync(allocateRequest, cancellationToken))
            {
                return true;
            }
            return false;
        }
        private async Task<bool> BurstExistAsync(int rafale, int customerId, CancellationToken cancellationToken)
        {
            bool isExist = await repository.GetQuery<SortingLocation>()
                .Where(x=>x.BurstId == rafale && x.CustomerId == customerId)
                .AnyAsync(cancellationToken);

            if (!isExist)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNoLongerExist, cancellationToken);
            }
            return true;
        }
        private async Task<bool> AllocateLocationToBoxAsync(AllocateLocationToBoxRequest allocateRequest, CancellationToken cancellationToken)
        {
            string furnitureCode = await BoxLocationExistAsync(allocateRequest.Bac, cancellationToken);
            if (!string.IsNullOrEmpty(furnitureCode))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "{0}", furnitureCode }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BinAlreadyAssignedToFurniture, errorParams, cancellationToken);
            }
            int state = await GetOrderStateAsync(allocateRequest.Bac, cancellationToken);
            if (state == 0)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.ContainerIsCurrentlyBeingPackaged, cancellationToken);
            }
            if (state == 3 || await IsBoxNumberinSortingExceptionAsync(allocateRequest.Bac, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.TankIsUndergoingAnomaly, cancellationToken);
            }
            SortingLocationRequest? sortingLocation = await GetSortingLocationByCodeAsync(allocateRequest.Emplacement, cancellationToken) ??
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BoxDoesNotExist, cancellationToken);
            
            if (sortingLocation.BurstId != allocateRequest.BurstId || sortingLocation.CustomerId != allocateRequest.CustomerId)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SlotIsNotAssignedToFurniture, cancellationToken);
            }

            long orderCountBurst = await GetOrderCountForBurstAsync(allocateRequest.BurstId, cancellationToken);
            long boxCountBurst = await GetBoxCountForBurstAsync(allocateRequest.BurstId, allocateRequest.CustomerId, cancellationToken);
            if (boxCountBurst >= orderCountBurst)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.SlotAlreadyAllocated, cancellationToken);
            }
            if (allocateRequest.Bac.IndexOf("BAC_") == -1)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.IdentifierIncorrectPleaseDestroyBin, cancellationToken);
            }
            AllocateLocationToBoxRequest request = new()
            {
                BurstId = allocateRequest.BurstId,
                CustomerId = allocateRequest.CustomerId,
                Bac = allocateRequest.Bac,
                Emplacement = allocateRequest.Emplacement,
            };
            await AllocateLocationToBoxinDBAsync(request, cancellationToken);
            boxCountBurst++;
            if (allocateRequest.GenerateModel)
            {
                if (!await BurstIsMonoOrderAsync(allocateRequest.BurstId, cancellationToken))
                {
                    throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstModeIsNotSingleControl, cancellationToken);
                }
                string orderNumber = await GetBurstOrderNumberAsync(allocateRequest.BurstId, cancellationToken);
                await CreateSortingLocationAsync(orderNumber, allocateRequest.BurstId, allocateRequest.CustomerId, cancellationToken);

                Dictionary<string, List<int>> burstProductModels = await GetBurstProductModelsAsync(allocateRequest.CustomerId, allocateRequest.BurstId, cancellationToken);
                foreach (var kvp in burstProductModels)
                {
                    int burstModelId = await CreateBurstModelAsync(allocateRequest.BurstId, kvp.Key, cancellationToken);
                    await UpdateBurstRetailBurstModelAsync(kvp.Value, burstModelId, cancellationToken);
                }
            }
            await repository.SaveChangesAsync(cancellationToken);
            return boxCountBurst >= orderCountBurst;
        }
        private async Task<string> BoxLocationExistAsync(string bac, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x=>x.BoxNumber == bac)
                .Select(x=>x.FurnitureCode)
                .FirstOrDefaultAsync(cancellationToken)?? "";
        }
        private async Task<int> GetOrderStateAsync(string bac, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<OrderBox>()
                .Where(x=>x.BoxNumber == bac)
                .OrderByDescending(x=>x.CreatedDate)
                .Select(x=>x.State)
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<bool> IsBoxNumberinSortingExceptionAsync(string bac, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingExceptionRecord>().Where(x=>x.BoxNumber == bac).AnyAsync(cancellationToken);
        }
        private async Task<SortingLocationRequest?> GetSortingLocationByCodeAsync(string emplacement, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x=>x.Code == emplacement)
                .Select(x=> new SortingLocationRequest
                {
                    SortingLocationId = x.SortingLocationId,
                    OrderNumber = x.OrderNumber,
                    CustomerId = x.CustomerId,
                    BoxNumber = x.BoxNumber,
                    BurstId = x.BurstId
                }).FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<long> GetOrderCountForBurstAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x=>x.BurstId == burstId)
                .DistinctBy(x=>x.OrderNumber)
                .CountAsync(cancellationToken);
        }
        private async Task<long> GetBoxCountForBurstAsync(int burstId, int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x=>x.BurstId == burstId && x.CustomerId == customerId && x.BoxNumber != null)
                .CountAsync(cancellationToken);
        }
        private async Task AllocateLocationToBoxinDBAsync(AllocateLocationToBoxRequest request, CancellationToken cancellationToken)
        {
            SortingLocation? sortingLocation = await repository.GetQuery<SortingLocation>()
                .Where(x => x.BurstId == request.BurstId
                && x.CustomerId == request.CustomerId
                && x.Code == request.Emplacement).FirstOrDefaultAsync(cancellationToken);
            if(sortingLocation != null)
            {
                sortingLocation.BoxNumber = request.Bac;
                await repository.UpdateAsync<SortingLocation>(sortingLocation, saveChanges: false, cancellationToken);
            }
        }
        private async Task<bool> BurstIsMonoOrderAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == burstId)
                .DistinctBy(x => x.OrderNumber)
                .CountAsync(cancellationToken) == 1;
        }
        private async Task<string> GetBurstOrderNumberAsync(int burstId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<BurstRetail>()
                .Where(x=>x.BurstId == burstId)
                .Select(x=>x.OrderNumber)
                .FirstOrDefaultAsync(cancellationToken)?? "";
        }
        private async Task<string> CreateSortingLocationAsync(string orderNumber, int burstId, int customerId, CancellationToken cancellationToken)
        {
            SortingLocationRequest? sortingLocation = await GetFirstSortedLocationFreeAsync(burstId, customerId, cancellationToken);
            if (sortingLocation == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.AllSlotsAreOccupiedPrepIsImpossible, cancellationToken);
            }
            List<SortingLocationRetailResult> sortingLocations = await ConvertLigneCommandeClientToSortingLocationEntitiesAsync(customerId, orderNumber, true);
            foreach (SortingLocationRetailResult sortingLocationRetail in sortingLocations)
            {
                sortingLocationRetail.SortingLocationId = sortingLocation.SortingLocationId;
                await CreateSortingLocationRetailAsync(sortingLocationRetail, cancellationToken);
            }

            sortingLocation.OrderNumber = orderNumber;

            await UpdateSortingLocationAsync(sortingLocation, cancellationToken);

            return sortingLocation.Code;
        }
        private async Task<SortingLocationRequest?> GetFirstSortedLocationFreeAsync(int burstId, int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x=>x.BurstId == burstId
                && x.CustomerId == customerId
                && x.OrderNumber != null
                && x.BoxNumber != null)
                .OrderBy(x=>x.Code)
                .Select(x=>new SortingLocationRequest
                {
                    SortingLocationId = x.SortingLocationId,
                    Code = x.Code,
                    BurstId = burstId
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
        private async Task<List<SortingLocationRetailResult>> ConvertLigneCommandeClientToSortingLocationEntitiesAsync(int customerId, string orderNumber, bool affectRemaining)
        {
            return
                await ( from orderLine in repository.GetQuery<OrderLine>()
                join product in repository.GetQuery<Product>()
                    on new { orderLine.CustomerId, orderLine.ProductCode }
                    equals new { product.CustomerId, product.ProductCode }
                where orderLine.CustomerId == customerId
                      && orderLine.OrderNumber == orderNumber
                      && product.Type == 'P'
                      && orderLine.Preparation == 1
                select new SortingLocationRetailResult
                {
                    BarCode = product.BarCode,
                    BarCodeInternal = product.BarCodeInternal,
                    CurrentQuantity = orderLine.CurrentQuantity,
                    ExternalCode = product.ExternalCode,
                    ProductCode = product.ProductCode,
                    ProductType = product.CategoryTypeCode,
                    Label = product.ProductName,
                    TotalQuantity = orderLine.Quantity,
                    RemainingQuantity = affectRemaining ? orderLine.Quantity : 0
                }).ToListAsync();
        }
        private async Task CreateSortingLocationRetailAsync(SortingLocationRetailResult request, CancellationToken cancellationToken)
        {
            SortingLocationRetail sortingLocationRetail = new SortingLocationRetail
            {
                SortingLocationId = request.SortingLocationId,
                ProductCode = request.ProductCode,
                BarCode = request.BarCode,
                BarCodeInternal = request.BarCodeInternal,
                TotalQuantity = request.TotalQuantity?? 0,
                RemainingQuantity = request.RemainingQuantity?? 0,
                ExternalCode = request.ExternalCode,
                CurrentQuantity = request.CurrentQuantity
            };
            await repository.AddAsync<SortingLocationRetail>(sortingLocationRetail, saveChanges: false, cancellationToken);
        }
        private async Task UpdateSortingLocationAsync(SortingLocationRequest request, CancellationToken cancellationToken)
        {
            SortingLocation? sortingLocation = await repository.GetQuery<SortingLocation>()
                .Where(x=>x.Code == request.Code)
                .FirstOrDefaultAsync(cancellationToken);

            if(sortingLocation != null)
            {
                sortingLocation.OrderNumber = request.OrderNumber;
                await repository.UpdateAsync<SortingLocation>(sortingLocation, saveChanges: false, cancellationToken);
            }
        }
        private async Task<Dictionary<string, List<int>>> GetBurstProductModelsAsync(int customerId, int burstId, CancellationToken cancellationToken)
        {
            var data = await (
                from burstRetail in repository.GetQuery<BurstRetail>()
                join product in repository.GetQuery<Product>()
                    on burstRetail.ProductCode equals product.ProductCode
                where product.CustomerId == customerId
                      && burstRetail.BurstId == burstId
                select new
                {
                    burstRetail.BurstRetailId,
                    product.Model
                }
            ).ToListAsync(cancellationToken);

            if (data.Any(x => string.IsNullOrWhiteSpace(x.Model)))
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.NotAllProductsHaveModelPrepIsImpossible, cancellationToken);

            return data.GroupBy(x => x.Model).ToDictionary(g => g.Key, g => g.Select(x => x.BurstRetailId).ToList());
        }
        private async Task<int> CreateBurstModelAsync(int burstId, string model, CancellationToken cancellationToken)
        {
            BurstModel burstModel = new BurstModel
            {
                BurstId = burstId,
                Model = model,
                State = 0,
            };
            await repository.AddAsync<BurstModel>(burstModel, saveChanges: false, cancellationToken);
            return burstModel.BurstModelId;
        }
        private async Task UpdateBurstRetailBurstModelAsync(List<int> burstRetailIds, int burstModelId, CancellationToken cancellationToken)
        {
            var burstRetails = await repository.GetQuery<BurstRetail>()
                .Where(x => burstRetailIds.Contains(x.BurstRetailId))
                .ToListAsync(cancellationToken);

            foreach (var retail in burstRetails)
                retail.BurstModelId = burstModelId;

            await repository.UpdateRangeAsync(burstRetails, saveChanges: false, cancellationToken);
        }

    }
}
