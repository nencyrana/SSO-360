using Crosslog.Crossdesk360.Application.Features.Prelevment.GetPrelevementList;
using Crosslog.Crossdesk360.Application.Features.Prelevment.ProductCodeChange;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IPrelevementService
    {
        Task<PickingPageLoadResult> GetPrelevementList(GetPrelevementListQuery query, CancellationToken token);
        Task<ProductCodeChangeResult> ProductTextChangedAsync(ProductCodeChangeCommand command, CancellationToken cancellationToken);
        Task<Result> CloseBurstAsync(int burstId, bool saveChanges, List<PickingResult>? pickingResults = null, CancellationToken token = default);
        Task<int> GetBurstCustomerIdAsync(int burstId, bool picked, CancellationToken cancellationToken);
        Task<int> GetBurstTypeAsync(int burstId, CancellationToken cancellationToken);
        Task UpdateBurstTypeAsync(int burstId, int burstType, bool saveChanges, CancellationToken cancellationToken);
        Task StartPickingBurstAsync(int burstId, string login, bool saveChanges = true, CancellationToken cancellationToken = default);
        Task<int> GetPendingRestockCountAsync(int customerId, CancellationToken cancellationToken);
        Task<bool> BurstIsClosedAsync(int burstId, CancellationToken cancellationToken);
        Task<string> GetBurstStateAsync(int burstId, CancellationToken cancellationToken);
        Task<int> GetLocationIdAsync(int warehouseId, string location, CancellationToken cancellationToken);
        Task<int> GetLocationGlobalQuantityAsync(int locationId, CancellationToken cancellationToken);
        Task RetreiveStockReservedForLocationAsync(int locationId, int quantity, bool saveChanges, CancellationToken cancellationToken);
        Task ManageRestockAsync(int customerId, string productCode, bool saveChanges, CancellationToken cancellationToken);
        Task RemoveQuantityStockAndReservedProductAsync(int customerId, string productCode, int quantity, bool saveChanges, CancellationToken cancellationToken);
        Task UpdateOrderDatePreleveAsync(int customerId, string orderNumber, bool saveChanges, CancellationToken cancellationToken);
        Task CreateStockEventAsync(CreateStockEventRequest request, bool saveChanges, CancellationToken cancellationToken);
    }
}
