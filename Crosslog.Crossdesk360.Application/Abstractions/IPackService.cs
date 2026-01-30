using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Application.Features.Order.GetPacksForClaim;
using Crosslog.Crossdesk360.Common.Shared;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPackService
    {
        Task<List<string>> GetPackNumbersAsync(int customerId, string orderNumber, CancellationToken ctx = default);
        Task DeletePackReturnsAsync(int customerId, string orderNumber, CancellationToken ctx = default);
        Task DeletePackByNumberAsync(int customerId, IReadOnlyList<string> packNumbers, CancellationToken ctx = default);
        Task DeletePackRetailByPackNumbersAsync(int customerId,
            IReadOnlyList<string> packNumbers, CancellationToken ctx = default);
        Task<List<ClaimRetailResult>> GetPacksForClaimAsync(GetPacksForClaimQuery query, CancellationToken cancellationToken = default);
        Task<List<PackResult>> GetOrderPacksAsync(string orderNumber, int customerId, CancellationToken ctx);
        Task<int?> GetPackIdByNumberAsync(string packNumber, int customerId, CancellationToken cancellationToken = default);
        Task<int?> GetPackIdByTrackingNumberAsync(string trackingNumber, int customerId, CancellationToken cancellationToken);
        Task<int?> GetReturnPackIdByNumberAsync(string packNumber, int customerId, CancellationToken cancellationToken);
        Task<int?> GetReturnPackIdByTrackingNumberAsync(string trackingNumber, int customerId, CancellationToken cancellationToken);
        Task<string> GetParcelReprintIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken);
        Task<string> GetReturnParcelReprintIdByPackNumberAsync(int customerId, string packNumber, CancellationToken cancellationToken);
        Task<Result> GetPackProductDetailAsync(string packNumber, CancellationToken cancellationToken = default);
        Task<Pack> GetPackByIdAsync(int packId, CancellationToken cancellationToken = default);
        Task<Pack> GetPackByIdAsync(int customerId, string orderNumber, int packId, CancellationToken cancellationToken = default);
        Task<List<Pack>> GetPacksByMasterPackIdAsync(int masterPackId, CancellationToken cancellationToken = default);
        Task<Result> CreatePacksAsync(string orderNumber, string printerParcelFormat, List<XLFlowPackResult> packsListToCreate, CancellationToken cancellationToken);
    }
}
