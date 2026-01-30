using Crosslog.Crossdesk360.Application.Features.Order.GetOrderNatures;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IOrderNatureService
    {
        Task<string> GetOrderNatureAsync(int customerId,
            GetOrdersResult customerOrder,
            CancellationToken cancellationToken = default);
        Task<bool> OrderNatureExistAsync(int customerId, string code, CancellationToken cancellationToken = default);
        Task<OrderNature?> GetOrderNatureByCodeAsync(int customerId,
            string nature,
            CancellationToken cancellationToken = default);
        Task<List<GetOrderNaturesResult>> GetOrderNaturesAsync(CancellationToken cancellationToken = default);
        Task<List<OrderNatureIntegrationRule>> GetOrderNatureIntegrationRulesAsync(int orderNatureId, int serie, CancellationToken cancellationToken = default);
    }
}
