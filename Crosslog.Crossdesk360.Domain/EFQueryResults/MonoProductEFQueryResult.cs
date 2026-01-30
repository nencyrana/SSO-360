namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class MonoProductEFQueryResult
    {
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string ProductCode { get; set; }
        public string CustomerCode { get; set; }
        public int BurstGlobalId { get; set; }
        public int? BurstGlobalGroupId { get; set; }
        public int ProcessType { get; set; }
        public int? ProductId { get; set; }
        public string MustScanStockSupportRamasseMono { get; set; }
    }

    public class ProductReadEFQueryResult
    {
        public string? ProductCode { get; set; }
        public int MultiPack { get; set; } = 0;
        public int SerialNumber { get; set; } = 0;
        public string? Model { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public int BoxPreparation { get; set; } = 0;
        public string ExternalCode { get; set; }
        public string? BarCode { get; set; }
        public string? BarCodeInternal { get; set; }
        public int CategoryTypeCode { get; set; } = 0;
        public string? ProductName { get; set; }
        public decimal? Height { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public string? PackingTypeCode { get; set; }
        public decimal? CalculatedWeight { get; set; }
        public int? Quantity { get; set; }
        public string? MultiBarCodes { get; set; }
        public string? Variants { get; set; }
    }
}
