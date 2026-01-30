using Crosslog.Crossdesk360.Application.Features.TriColis.ColisTextChanged;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ITriColisService
    {
        Task<ColisTextChangedResult> ColisTextChangedAsync(string colisText, string zoneParam, string zoneText, CancellationToken cancellationToken =default);
        Task UpdateMasterAirWayBillStateAsync(int masterAirWayBillId, int newState, bool saveChanges = true, CancellationToken cancellationToken = default);
        Task AddMasterEventAsync(int masterAirWayBillId, string name, int state, bool saveChanges = true, CancellationToken cancellationToken = default);
        Task<int> GetPackageTypeAsync(string collectName, CancellationToken cancellationToken = default);
        Task<string> CreateNewMasterPackButtonClickAsync(int warehouseId, string colisText, string carrierText, string pickPointNumber, string printerName, CancellationToken cancellationToken = default);
        Task ValidateTriClickAsync(string colisText, string zoneParam, string zoneText, string carrierText, string pickPointNumber, CancellationToken cancellationToken = default);
        Task PaletteTextChangedAsync(string paletteText, string colisText, string zoneParam, string zoneText, string carrierText, string pickPointNumber, CancellationToken cancellationToken =default);
    }
}
