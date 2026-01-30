using Crosslog.Crossdesk360.Application.Features.EasyColis;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IEasyColisService
    {
        Task<IEnumerable<GetLatestPackForCustomerResult>> GetLatestPackForCustomerAsync(bool getAlsoTheReverseCarriers, CancellationToken ctx = default);
        Task<GetCommunicationResult> GetCommunicationAsync(CancellationToken cancellationToken);
        Task<List<TruckResult>> GetTruckForCustomerAsync(GetTrucksForCustomerQuery request,
            CancellationToken cancellationToken);

        Task<byte[]?> ExportTrackingAsync(int truckId, CancellationToken cancellationToken);
        Task<Result> PrintTruckDocumentsAsync(int truckId, CancellationToken cancellationToken);

    }
}
