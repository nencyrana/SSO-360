using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IChargmentService
    {
        Task<List<StandardListResult>> WarehouseIndexChangedAsync(int warehouseId, CancellationToken cancellationToken = default);

    }
}
