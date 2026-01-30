using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IWsShipmentService
    {
        Task<Result> DeclarePacksAsync(DeclarePacksSoapRequest request);
        Task<List<XLCollectionReturnV2Result>> GetAvailableSlotsV2Async(
            ShipmentResult shipmentResult,
            AvailableSlotsV2SoapRequest availableSlotsV2SoapRequest,
            EstablishmentResult establishment,
            short type, CancellationToken ctx);
        Task<CollectRetailResult> CreateCollectAsync(ShipmentResult shipmentResult, Guid collectTemporaryId, short type);
        Task<Result> CancelCollectV2Async(ShipmentResult credentials, Guid collectTemporaryId, short type);
    }
}
