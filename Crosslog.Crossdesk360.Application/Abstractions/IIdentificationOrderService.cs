using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseIdentificationOrder;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders;
using Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetSupplierOrderRetail;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IIdentificationOrderService
    {
        Task<IdentificationOrderListResult> GetSupplierOrdersListAsync(IdentificationOrderQuery query, CancellationToken token);
        Task CloseArrivalOrderAsync(int arrivalRetailId, CancellationToken token);
        Task<SupplierOrderRetailResult> GetSupplierOrdersRetailsAsync(GetSupplierOrderRetailQuery query, CancellationToken token);
        Task<bool> CloseCommandeFournisseurAsync(CloseIdentificationOrderQuery query, CancellationToken token);
        Task DoTraceAsync(TracingGenericResult tracingGenericResult, CancellationToken token);
    }
}
