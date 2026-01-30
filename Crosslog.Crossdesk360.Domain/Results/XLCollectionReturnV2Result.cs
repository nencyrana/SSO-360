namespace Crosslog.Crossdesk360.Domain.Results
{
    public class XLCollectionReturnV2Result
    {
        public Guid CollectTemporaryId { get; set; }
        public DateTime CollectionTimeStart { get; set; }
        public DateTime CollectionTimeEnd { get; set; }
    }

    public class CollectRetailResult
    {
        public Guid CollectId { get; set; }
        public Guid CustomerId { get; set; }
        public string CollectNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CarrierServiceCode { get; set; }
        public int Quantity { get; set; }
        public decimal Weight { get; set; }
        public short Type { get; set; }
        public string ContactName { get; set; }
        public string CompanyName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public short Billed { get; set; }
        public Guid BrandId { get; set; }
        public Guid UserId { get; set; }
        public string SpecialInstruction { get; set; }

        // Example of a public method (optional)
        public override string ToString()
        {
            return $"{CollectNumber} | {StartDate:yyyy-MM-dd} to {EndDate:yyyy-MM-dd} | {City}, {CountryCode}";
        }
    }

}
