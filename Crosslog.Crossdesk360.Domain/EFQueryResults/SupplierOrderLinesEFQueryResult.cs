namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class SupplierOrderLinesEFQueryResult
    {
        public string? ProductCode { get; set; }
        public string? ExternalCode { get; set; }
        public int TvaCode { get; set; }
        public decimal? UnitPriceIncludingTva { get; set; }
        public string? BarCode { get; set; }
        public string? Supplier { get; set; }
        public string? ProductName { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int? TotalQuantityMovement { get; set; }
    }

}
