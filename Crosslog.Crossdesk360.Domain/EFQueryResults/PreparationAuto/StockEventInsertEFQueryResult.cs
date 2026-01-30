namespace Crosslog.Crossdesk360.Domain.EFQueryResults.PreparationAuto
{
    public class StockEventInsertEFQueryResult
    {
        public string MovementCode { get; set; }
        public string ProductCode { get; set; }
        public DateTime EventDate { get; set; }
        public TimeSpan EventTime { get; set; }
        public string Login { get; set; }
        public int QuantityStock { get; set; }
        public int QuantityMovement { get; set; }
        public string Comment { get; set; }
        public string LocationNumber { get; set; }
        public string LocationNumberTarget { get; set; }
        public string OrderNumber { get; set; }
        public int CustomerId { get; set; }
        public string SupplierArrivalRetailId { get; set; }
        public int QuantityVariant { get; set; }
        public DateTime? SupplierArrivalRetailDate { get; set; }
    }

    public class LocationUpdateEFQueryResult
    {
        public int LocationId { get; set; }
        public int NewReservedQuantity { get; set; }
        public int NewQuantity { get; set; }
        public string ProductCode { get; set; }
        public int? ProductLotId { get; set; }
        public int? ProductVariantId { get; set; }
        public int? CustomsDeclarationId { get; set; }
        public int? CustomsClearanceId { get; set; }
        public int Full { get; set; }
    }

    public class ProductsNeedingRestockEFQueryResult
    {
        public int CustomerId { get; set; }
        public string ProductCode { get; set; }
    }

    public class ReservedStockSummary
    {
        public int BurstId { get; set; }
        public int CustomerId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
