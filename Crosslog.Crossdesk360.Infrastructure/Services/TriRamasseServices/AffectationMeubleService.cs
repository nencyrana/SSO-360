using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationMeuble.RafaleTextChange;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services.TriRamasseServices
{
    public class AffectationMeubleService(
        IGlobalCustomerRepository repository,
        IPrelevementService prelevementService,
        IUserContext userContext,
        ICustomExceptionService customExceptionService,
        IGlobalCustomerService globalCustomerService
        )
        : IAffectationMeubleService
    {
        public async Task<RafaleTextChangeResult> RafaleTextChangeAsync(RafaleTextChangeCommand command, CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);

            int changeCustomerId = await prelevementService.GetBurstCustomerIdAsync(command.Rafale, false, cancellationToken);
            if (changeCustomerId == 0) throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExistOrIncorrectStatus, cancellationToken);

            int actualBurstType = await prelevementService.GetBurstTypeAsync(command.Rafale, cancellationToken);
            if (actualBurstType == 0)
            {
                await prelevementService.UpdateBurstTypeAsync(command.Rafale, command.BurstType, false, cancellationToken);
            }
            else if (actualBurstType != command.BurstType)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstInitiatedInDiffModeOprIsImpossible, cancellationToken);
            }
            SortingLocationRequest request = new SortingLocationRequest
            {
                CustomerId = customerId,
                FurnitureCode = command.Meuble,
                BurstId = command.Rafale,
                Login = login
            };
            await AllocateBurstToFurnitureAsync(request, true, cancellationToken);
            if(command.BurstType == 1 || command.BurstType == 3)
            {
                await prelevementService.StartPickingBurstAsync(command.Rafale, login, false, cancellationToken);
            }
            await repository.SaveChangesAsync(cancellationToken);
            return new RafaleTextChangeResult { ChangeCustomerId = changeCustomerId };
        }
        private async Task AllocateBurstToFurnitureAsync(SortingLocationRequest request, bool picked, CancellationToken cancellationToken)
        {

            if (!await FurnitureExistAsync(request.FurnitureCode, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.FurnitureNotExist, cancellationToken);
            }
            if (!await FurnitureIsFreeAsync(request.FurnitureCode, cancellationToken))
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.FurnitureIsInUse, cancellationToken);
            }
            int burstId = await LoginIsAllocateToBurstAsync(request.Login, cancellationToken);
            if (burstId > -1)
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "{burstId}", burstId.ToString() }
                };
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.FurnitureIsSortedPlsClose, errorParams, cancellationToken);
            }
            bool? burstIsEnded = await BurstIsEndedAsync(request.CustomerId ?? 0, request.BurstId ?? 0, picked, cancellationToken);
            if (burstIsEnded == null)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstNotExistOrSampled, cancellationToken);
            }
            if (burstIsEnded.Value)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.BurstHasFinishedbeingPrepared, cancellationToken);
            }
            (int orderCount, int sortingCount) = await GetCountAsync(request.BurstId ?? 0, request.FurnitureCode, cancellationToken);

            if (orderCount > sortingCount)
            {
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.FurnitureCompartmentInSufficiant, cancellationToken);
            }
            await AllocateBurstToFurnitureAsync(request, cancellationToken);
            await UpdateBurstSortingStartIndicatorAsync(request.BurstId ?? 0, request.Login, false, cancellationToken);
        }
        private async Task<bool> FurnitureExistAsync(string furnitureCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>().Where(x=>x.FurnitureCode == furnitureCode).AnyAsync(cancellationToken);
        }
        private async Task<bool> FurnitureIsFreeAsync(string furnitureCode, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>().Where(x=>x.FurnitureCode == furnitureCode && x.BurstId != null).AnyAsync(cancellationToken);
        }
        private async Task<int> LoginIsAllocateToBurstAsync(string login, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<SortingLocation>()
                .Where(x=>x.Login == login)
                .Select(x=>x.BurstId)
                .FirstOrDefaultAsync(cancellationToken)?? -1;
        }
        private async Task<bool?> BurstIsEndedAsync(int customerId, int burstId, bool picked, CancellationToken cancellationToken)
        {
            var result = await repository.GetQuery<BurstRetail>()
                .Join(repository.GetQuery<Burst>(), br=>br.BurstId, b=>b.BurstId, (br, b) => new { Burst = b, BurstRetail = br })
                .Where(x=>x.Burst.BurstId == burstId && x.Burst.CustomerId == customerId && (!picked || x.Burst.State == "40"))
                .GroupBy(x => 1)
                .Select(g => new
                {
                    QuantitySum = g.Sum(x=>x.BurstRetail.Quantity),
                    SortedQuantity = g.Sum(x=>x.BurstRetail.SortedQuantity)
                }).FirstOrDefaultAsync(cancellationToken);
            if (result == null || result.QuantitySum == 0)
                return null;
            return result.SortedQuantity >= result.QuantitySum;

        }
        private async Task<(int, int)> GetCountAsync(int burstId, string furnitureCode, CancellationToken cancellationToken)
        {
            int orderCount = await repository.GetQuery<BurstRetail>()
                .Where(x => x.BurstId == burstId)
                .Select(x => x.OrderNumber)
                .Distinct()
                .CountAsync(cancellationToken);

            int sortingCount = await repository.GetQuery<SortingLocation>()
                .Where(x => x.FurnitureCode == furnitureCode)
                .CountAsync(cancellationToken);

            return (orderCount, sortingCount);
        }
        private async Task AllocateBurstToFurnitureAsync(SortingLocationRequest request, CancellationToken cancellationToken)
        {
            List<SortingLocation>? sortingLocation = await repository.GetQuery<SortingLocation>()
                .Where(x=>x.FurnitureCode == request.FurnitureCode).ToListAsync(cancellationToken);
            if(sortingLocation != null)
            {
                foreach(SortingLocation sortingLocation1 in sortingLocation)
                {
                    sortingLocation1.BurstId = request.BurstId;
                    sortingLocation1.CustomerId = request.CustomerId;
                    sortingLocation1.Login = request.Login;
                }
                await repository.UpdateRangeAsync(sortingLocation, saveChanges: false, cancellationToken);
            }
        }
        public async Task UpdateBurstSortingStartIndicatorAsync(int burstId, string login, bool saveChanges, CancellationToken cancellationToken)
        {
            Burst? burst = await repository.GetQuery<Burst>().Where(x=>x.BurstId == burstId && x.SortingStart != null).FirstOrDefaultAsync(cancellationToken);
            if(burst != null)
            {
                burst.SortingStart = DateTime.Now;
                burst.SortingLogin = login;
                await repository.UpdateAsync(burst, saveChanges, cancellationToken);
            }
        }
    }
}
