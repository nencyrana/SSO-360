using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.Zone;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using static Crosslog.Crossdesk360.Domain.Results.BillingResult;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IQuickAccessService
    {
        Task<List<GetCountriesResult>> GetCountriesCacheAsync(CancellationToken cancellationToken);
        Task<List<GetOrderStatesResult>> GetOrderStatesForSearchCacheAsync(GetOrderStatesForSearchQuery query, CancellationToken cancellationToken);
        Task<List<GetCarrierListResult>> GetCarrierListCacheAsync(GetCarrierListQuery query, CancellationToken cancellationToken);
        // Task<List<GetBrandListResult>> GetBrandListCacheAsync(GetBrandListQuery query, CancellationToken cancellationToken);
        Task<Dictionary<string, string>> GetOrderStateFromCodeAsync(List<string> stateCodes, CancellationToken cancellationToken = default);
        Task<Dictionary<string, string>> GetCarrierNameFromCodeAsync(List<string> carrierCodes, CancellationToken cancellationToken = default);
        Task<bool> RefreshCacheVersionAsync(string? key = null, CancellationToken ctx = default);
        Task<List<CustomerParameterValueResult>> GetBillingTypesAsync(CancellationToken ctx = default);
        Task<List<GetOrderStatesResult>> GetOrderStatesAsync(CancellationToken ctx);
        Task<ShipmentResult> GetShipmentCredentialsAsync(int customerId, CancellationToken ctx = default);
        Task<Result> WsShipmentCancelOrderAsync(string orderNumber, int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsDocumentGetByIdAsync(Guid parcelId, int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsShipmentCreateReturnAsync(XLCarrierCustomerOrderBusinessResult xlCarrierCustomerOrderBusinessResult, XLCarrierShippingServiceBusinessResult xlCarrierShippingServiceBusinessResult, string parcelFormat, XLCarrierPackBusinessResult xLCarrierPackBusinessResult, int customerId, CancellationToken cancellationToken = default);
        Task<string> GetCustomerNameAsync(int customerId, CancellationToken cancellationToken = default);

        Task<string> GetCustomerGuidAsync(int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsShipmentPickupPointAsync(string pickupPointCode, string carrierServiceCode, string countryCode, int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsCartographySetCMSClosestPickUpPointAsync(string orderNumber, string customerGuid, string carrierCode, CartographyResult.DeliveryAddress deliveryAddress, int maxDistanceSetClosestPickupPoint, int customerId, CancellationToken cancellationToken = default);
        Task<bool> UpdateOrderStateAsync(int customerId, string orderNumber, string state, CancellationToken cancellationToken=default, bool saveChanges =true);
        Task<Event> CreateOrderEventAsync(CreateOrderEventCommand createOrderEventCommand, bool saveChanges=true, CancellationToken cancellationToken=default);
        Task<Result> WsCartographyGetPickUpPointSelectionAsync(string token, int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsTrackingCreateTrackingPageShortLinkAsync(string orderNumber, int customerId, CancellationToken cancellationToken = default);
        public string SerializeResult(object entity);
        Task<Result> WsBillingCalculatePackClaimCarrierAsync(List<PackClaimDeclarationResult> packClaimDeclaration, string orderNumber, int customerId, string env, CancellationToken cancellationToken = default);
        Task<Result> WsBillingCarrierCompensationAsync(string trackingNumber, decimal amount, string login, string env, int customerId, CancellationToken cancellationToken = default);
        Task<Result> WsDocumentGenerateCustomerAsync(Guid customerGuid, int customerId, string templateCode, string databaseName, string orderNumber, string[] parameters, string format, CancellationToken cancellationToken = default);
        Task<Result> WsBillingCreateInvoiceRetailScheduledAsync(string surchargeCode, bool shipment, string username, string description, string orderNumber, decimal? price, string server, int customerId, string customerCode, CancellationToken cancellationToken = default);
        Task<List<ShipmentResult>> GetShipmentCredentialsByCustomerIdsAsync(int[] customerIds, CancellationToken ctx = default);
        Task<Result> WsShipmentDeclarePacksAsync(string username, string password, Guid carrierId, string collectName, string[] packsNumber, string expeditionNumber, CancellationToken cancellationToken);
        Task<Result> RefreshCacheAsync(string key, CancellationToken cancellationToken);
        Task<List<GetCountriesResult>> GetCountriesAsync(CancellationToken cancellationToken);
        Task<Result> GenerateGiftCardAsync(Guid customerGuid, int customerId, string orderNumber, string databaseName, CancellationToken token);
        Task<Result> DownloadAsync(Guid customerGuid, int customerId, string documentFormatName, string orderNumber, string url, CancellationToken token);
        Task<Result> WsDocumentCreateAsync(Guid customerGuid, string documentTypeName, string documentFormatName, byte[] content, int customerId, CancellationToken cancellationToken = default);
        Task<List<GetZoneResult>> GetZonesCacheAsync(CancellationToken cancellationToken);
        Task<List<WarehouseListResult>> GetAllWarehouseListAsync(CancellationToken cancellationToken);
    }
}
