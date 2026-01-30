namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class ValidateCarrierCodeRequest
    {
        public int CustomerId { get; set; }
        public string CarrierCode { get; set; } = null!;
        public string CountryCode { get; set; } = null!;
        public decimal ProductsWeight { get; set; }
        public decimal ProductsAmount { get; set; }
        public string ZipCode { get; set; } = null!;
        public int PhoneFlag { get; set; }
        public int ProductNatureId { get; set; }
        public int OrderNatureId { get; set; }
        public int BrandId { get; set; }
    }
}
