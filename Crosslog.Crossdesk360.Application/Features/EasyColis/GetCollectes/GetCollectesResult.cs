namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes
{
    public class GetCollectesResult
    {
        public int BagCount { get; set; }
        public EstablishmentResult Establishment { get; set; }
        public List<UpcomingCollectesResult> Collects { get; set; }
    }

    public class UpcomingCollectesResult
    {
        public CollectResult Collect { get; set; }
        public List<CollectParcelResult> CollectParcels { get; set; }
        public string ServiceName { get; set; }
    }

    public class CollectResult
    {
        public Guid CollectId { get; set; }
        public Guid CustomerId { get; set; }
        public int Quantity { get; set; }
        public string? CollectNumber { get; set; }
        public string? CarrierServiceCode { get; set; }
        public string? ServiceName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Weight { get; set; }
    }

    public class CollectParcelResult
    {
        public Guid CollectParcelId { get; set; }
        public Guid CustomerId { get; set; }
        public required string CollectNumber { get; set; }
        public required string TrackingNumber { get; set; }
        public Guid DocumentId { get; set; }
        public required string DocumentFormat { get; set; }
    }

    public class EstablishmentResult
    {
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string? Address3 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public Guid CountryId { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string ContactName { get; set; }
    }
}
