using Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange;
using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IExpeditionService
    {
        Task<Result> GenerateReturnParcelFileAsync(int customerId, string orderNumber, string shipmentUsername, string shipmentPassword, string carrierServiceCode, bool allowMultipleReturns, bool userInterface, CancellationToken cancellationToken = default);
        Task<List<PackResult>> GetReturnPacksAsync(int customerId, string orderNumber, CancellationToken cancellationToken = default);
        Task<TransportPlanEvaluatedResult> EvaluateTransportPlanAsync(TransportPlanEvaluatedResult transportPlanEvaluatedResult);
        Task DeleteTemporaryPackAsync(int customerId, string orderNumber, CancellationToken ctx = default);
        Task<Guid> GetCN23DocumentForOrderAsync(int customerId, Guid customerGuid, string orderNumber, CancellationToken cancellationToken);
        Task<StandardListResult?> GetParcelIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken = default);
        Task UpdateDocumentPrintedAsync(int customerId, string orderNumber, int state, CancellationToken cancellationToken = default);
        Task<List<OrderProductsResult>> GetOrderProductsAsync(string boxNumber, Order order, CancellationToken cancellationToken);
    }
}
