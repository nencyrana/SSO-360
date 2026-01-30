namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class ShopifyProductCombinationEFQueryResult
    {
        public Guid Customerid { get; set; }
        public Guid ProductId { get; set; }
        public Guid? BrandId { get; set; }
        public Guid ProductCombinationId { get; set; }
        public required string Code { get; set; }
        public int? Quantity { get; set; }
        public required string Content { get; set; }
        public string? SecondaryCode { get; set; }
    }
}
