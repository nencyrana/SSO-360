namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class GetProductCodesEFQueryResult
    {
        public string ProductCode { get; set; }
        public int CustomerId { get; set; }
        public int IsFoundByBarCode { get; set; }
        public int? ProductVariantId { get; set; }
        public int? ProductVariantCode { get; set; }
        public int? ProductVariantLabel { get; set; }
        public int? ProductVariantQuantity { get; set; }
    }
}
