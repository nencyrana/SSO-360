using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IStockSupportService
    {
        Task<List<StockSupport>> CreateStockSupportsAsync(IReadOnlyList<StockSupport> stockSupports, PrintData? printData, CancellationToken cancellationToken = default);
        Task<StockSupportType?> GetTheTypeOfAStockSupportAsync(int stockSupportTypeId);
        Task SetStockSupportStateAsync(StockSupport updatedStockSupport, CancellationToken cancellationToken = default);
        Task<int> CreateOrUpdateQuantityStockSupportProductAsync(StockSupportProduct stockSupportProduct, CancellationToken cancellationToken = default);
    }
}
