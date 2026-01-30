using Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductReserve;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IRangementService
    {
        Task UpdateProductReserveAsync(UpdateProductReserveCommand command, CancellationToken cancellationToken);
    }
}
