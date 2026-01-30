using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneChange;
using Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneProductCodeChange;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions.MonoProductService
{
    public interface IAffectationZoneService
    {
        Task<List<ZoneResult>> ProductTextChangeAsync(ZoneProductCodeChangeCommand command, CancellationToken cancellationToken);
        Task<bool> ZoneTextChangeAsync(ZoneTextChangeCommand command, CancellationToken cancellationToken);
        Task<BurstGlobalResult> GetOrderMonoRetailAsync(OrderMonoRetailRequest request, CancellationToken cancellationToken);
    }
}
