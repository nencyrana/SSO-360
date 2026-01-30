using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Preparer;
using Crosslog.Crossdesk360.Application.Features.PreparationAuto.Reprint;
using Crosslog.Crossdesk360.Domain.RequestModels.PreparationAutoRequestModels;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPreparationAutoService
    {
        Task<PreparerResult> PreparerAsync(PreparerCommand command, CancellationToken cancellationToken);
        Task<bool> ReprintAsync(ReprintCommand command, CancellationToken cancellationToken);
        Task AddQuantityPickedSortedToBurstAsync(AddQuantityPickedSortedToBurstRequestModel request, CancellationToken cancellationToken);
    }
}
