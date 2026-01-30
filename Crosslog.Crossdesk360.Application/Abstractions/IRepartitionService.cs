
using static Crosslog.Crossdesk360.Domain.RequestModels.RepartitionRequests;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IRepartitionService
    {
        Task<string> CreateAutomaticTruckAsync(CreateAutomaticTruckRequest request, CancellationToken cancellationToken = default);
        Task<List<string>> DeclareTruckAsync(DeclareTruckRequest request, CancellationToken cancellationToken = default);
        Task<int> CreateMasterPackAsync(int warehouseId, string collectName, string pickupPointNumber, bool isVirtual ,CancellationToken cancellationToken);
        Task<string> CreateTruckAsync(int warehouseId, string collectName, string printerName, CancellationToken cancellationToken);
        Task<string?> GetCollectNameFromDBAsync(string parcelBarCode, CancellationToken cancellationToken = default);
        Task<int> UpdateTruckAsync(int warehouseId, int truckId, string identifiant, CancellationToken cancellationToken = default);
        Task<int> GetMasterPackCountAsync(int warehouseId, string collectName, CancellationToken cancellationToken = default);



    }
}
