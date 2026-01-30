using Crosslog.Crossdesk360.Application.Features.AffectationRafale;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IAffectationRafaleService
    {
        Task<bool> AllocateBurstToBoxAsync(UpdateBurstBoxCommand command, CancellationToken cancellationToken);
    }
}
