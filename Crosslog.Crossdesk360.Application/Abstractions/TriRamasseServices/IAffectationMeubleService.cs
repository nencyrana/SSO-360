using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationMeuble.RafaleTextChange;

namespace Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices
{
    public interface IAffectationMeubleService
    {
        Task<RafaleTextChangeResult> RafaleTextChangeAsync(RafaleTextChangeCommand command, CancellationToken cancellationToken);
        Task UpdateBurstSortingStartIndicatorAsync(int burstId, string login, bool saveChanges, CancellationToken cancellationToken);
    }
}
