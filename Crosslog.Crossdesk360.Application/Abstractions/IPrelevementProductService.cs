using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.LocationChange;
using Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.ValidatePrelevementModele;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.CloseBurst;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange;
using Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RowClicked;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPrelevementProductService
    {
        Task<ListeModeleRafaleChangeResult?> ListeModeleRafaleChangeAsync(ListeModeleRafaleChangeCommand command, CancellationToken cancellationToken);
        Task<bool> CloseBurstModelAsync(ListeModeleCloseBurstCommand command, CancellationToken cancellationToken);
        Task<bool> UpdateBurstModelLoginAsync(UpdateBurstModelCommand command, CancellationToken cancellationToken);
        Task<List<PickingResult>> GetBurstModelRetailAsync(int burstId, bool close, CancellationToken cancellationToken);
        Task<bool> ValidatePrelevementModeleAsync(ValidatePrelevementModeleCommand command, CancellationToken cancellationToken);
        Task<LocationMobileResult> LocationChangeAsync(LocationChangeCommand command, CancellationToken cancellationToken);
    }
}
