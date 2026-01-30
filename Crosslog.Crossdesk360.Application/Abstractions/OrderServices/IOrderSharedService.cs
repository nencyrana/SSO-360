using Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderEvents;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacks;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.RequestModels;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions.OrderServices
{
    public interface IOrderSharedService
    {
        Task<GetOrdersResult?> GetOrderRetailAsync(GetByOrderNumberQuery query, CancellationToken ctx = default);
        Task<bool> ValidateCarrierCodeAsync(ValidateCarrierCodeRequest request, CancellationToken cancellationToken = default);
        Task<string> GetCarrierCodeAsync(int customerId,
            string carrierServiceCode,
            string countryCode,
            decimal productsWeight,
            decimal productsAmount,
            string zipCode,
            int phoneFlag,
            int productNatureId,
            int orderNatureId,
            int brandId,
            CancellationToken cancellationToken = default);
        Task<Result> GetPacksAsync(GetPacksQuery query, CancellationToken ctx = default);
        Task<List<OrderLineResult>> GetOrderLinesAsync(GetOrderLinesQuery query, CancellationToken cancellationToken = default);
        Task<List<EventResult>> GetOrderEventsAsync(GetOrderEventsQuery query, CancellationToken cancellationToken = default);
    }
}
