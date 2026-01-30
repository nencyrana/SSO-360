using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IOrderCarrierService
    {
        Task<bool> CheckCarrierIfManagedByCustomerAsync(
                        int customerId,
                        CreateOrderCommand customerOrder,
                        bool newOrder,
                        CancellationToken cancellationToken);

        Task<bool> UpdateOrderCarrierAsync(int customerId, string orderNumber, string carrierCode, decimal orderGauge, CancellationToken cancellationToken);

        Task<bool> IsCarrierPlanningBlockedAsync(string carrierCode, CancellationToken cancellationToken = default);

        Task<bool> IsCarrierPickupPointAsync(string carrierCode, CancellationToken cancellationToken = default);

        Task<Result> GetCarrierIncotermsAsync(GetCarrierIncotermsQuery query, CancellationToken cancellationToken = default);
        Task DeleteCarrierServiceErrorAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<string> GetCarrierCountryIncotermAsync(int customerId,
            int countryId,
            int carrierId,
            CancellationToken cancellationToken = default);
        Task CreateCarrierServiceErrorAsync(int customerId, string carrierCode, string orderNumber, CancellationToken cancellationToken);
        Task<bool> ExistCarrierServiceCodeAsync(int customerId, string carrierCode, CancellationToken cancellationToken = default);

        Task<bool> ExistCarrierServiceErrorAsync(int customerId, string carrierCode, string orderNumber, CancellationToken cancellationToken = default);
        Task<string?> GetIncotermInternalAsync(
            GetOrdersResult customerOrder,
            CancellationToken cancellationToken);
        Task<List<StandardListResult>> GetCarrierReturnAsync(string countryCode, CancellationToken cancellationToken = default);
        Task<Carrier?> GetCarrierByCodeAsync(string carrierCode, CancellationToken cancellationToken = default);
    }
}
