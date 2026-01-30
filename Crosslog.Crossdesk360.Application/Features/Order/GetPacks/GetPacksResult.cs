using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPacks
{
    public class GetPacksResult
    {
        public string PackNumber { get; set; }
        public decimal Poids { get; set; }                      // WeightEstablished
        public string State { get; set; }                       // PackStateCodeExternal
        public string TrackingNumber { get; set; }
        public string? TrackingUrl { get; set; }
        public string? ParcelBarCode { get; set; }
        public decimal InsuranceValue { get; set; }
        public int? MasterPackId { get; set; }
        public int? TruckId { get; set; }
        public int? HouseAirWaybillId { get; set; }
        public string? HouseAirWaybillCode { get; set; }
        public int? CustomsState { get; set; }
        public decimal PoidsTransporteur { get; set; }          // CarrierWeight
        public string PackStateLabel { get; set; }
        public string? PackInformation1 { get; set; }           // PackageInformation1
        public string? PackInformation2 { get; set; }           // PackageInformation2
        public string? PackInformation3 { get; set; }           // PackageInformation3
        public int PackId { get; set; }
        public DateTime? ShippingDate { get; set; }              // CreatedDate
        public string ShippingMode { get; set; }                // CarrierCode
        public string ShippingName { get; set; }                // CarrierName

        [NotMapped]
        public string? TrackingNumberLink { get; set; }
        [NotMapped]
        public string? CarrierName { get; set; }
        [NotMapped]
        public string? ParcelIdText { get; set; }
        [NotMapped]
        public int? ParcelId { get; set; }
        [NotMapped]
        public int Counter { get; set; }
        [NotMapped]
        public int? MasterAirWaybillId { get; set; }
        [NotMapped]
        public string? MasterAirWaybillCode { get; set; }
        [NotMapped]
        public string? HouseAirWaybillBookingNumber { get; set; }
        [NotMapped]
        public DateTime? ReturnCreatedDate { get; set; }
        [NotMapped]
        public DateTime? ReturnUsageDate { get; set; }
        [NotMapped]
        public DateTime? ReturnDeliveryDate { get; set; }
        [NotMapped]
        public object? Pod { get; set; }
        [NotMapped]
        public object? PackRetailEntities { get; set; }
        [NotMapped]
        public decimal PackAmount { get; set; }
    }
}
