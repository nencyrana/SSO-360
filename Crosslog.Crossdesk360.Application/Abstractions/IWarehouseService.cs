using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IWarehouseService
    {
        Task<List<WarehouseResult>> GetWarehouseAsync(CancellationToken cancellationToken = default);
    }
}
