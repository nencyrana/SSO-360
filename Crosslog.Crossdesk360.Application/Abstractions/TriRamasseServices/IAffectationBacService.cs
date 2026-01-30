using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.BacTextChange;
using Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.RafaleTextChange;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices
{
    public interface IAffectationBacService
    {
        Task<RafaleTextChangeResult?> RafaleTextChangeAsync(RafaleTextChangeQuery query, CancellationToken cancellationToken);
        Task<bool> BacTextChangeAsync(BacTextChangeCommand command, CancellationToken cancellationToken);
    }
}
