using Crosslog.Crossdesk360.Application.Features.EasyColis.CheckCollectRequest;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICollectService
    {
        Task<List<UpcomingCollectesResult>> LoadUpcomingCollectsAsync(int customerId,
           Guid customerGuid,
           CancellationToken cancellationToken);
        Task<short> GetBagCountAsync(Guid customerId, CancellationToken cancellationToken);

        Task<EstablishmentResult> GetEstablishmentAsync(Guid customerId, CancellationToken cancellationToken);

        Task<List<XLCollectionReturnV2Result>> CheckCollectRequestAsync(
            Guid customerGuid,
            int customerId,
            CheckCollectRequestQuery request,
            CancellationToken cancellationToken);

        Task<string> ValidatePickupRequestAsync(int customerId, Guid collectTemporaryId, CancellationToken cancellationToken);
        Task<string> UpdateBagCountAsync(Guid customerGuid, int customerId, short quantity, CancellationToken cancellationToken);
        Task<List<CollectParcelResult>> GetCollectLabelsAsync(Guid customerId, string collectNumber, CancellationToken cancellationToken);
        Task<Result> DeleteCollectAsync(Guid customerGuid, int customerId, string collectNumber, CancellationToken cancellationToken);
    }
}
