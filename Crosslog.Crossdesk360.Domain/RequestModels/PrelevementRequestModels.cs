namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class AddQuantityBurstRequest
    {
        public int WarehouseId { get; set; }
        public int CustomerId { get; set; }
        public int BurstId { get; set; }
        public string Location { get; set; }
        public int LocationId { get; set; }
        public string Login { get; set; }
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public int ProductVariantQuantity { get; set; }
    }

    public class CreateStockEventRequest
    {
        public string MovementCode { get; set; }
        public string Source { get; set; }
        public string ProductCode { get; set; }
        public int StockQuantity { get; set; }
        public int MovementStock { get; set; }
        public string Comment { get; set; }
        public string Login { get; set; }
        public string Location { get; set; }
        public string LocationCible { get; set; }
        public int CustomerId { get; set; }
        public string SupplierArrivalRetailId { get; set; }
        public int ProductVariantQuantity { get; set; }
        public DateTime? SupplierArrivalRetailDate { get; set; }
    }
    public class AddQuantityPickedToBurstRequest
    {
        public int BurstId { get; set; }
        public string ProductCode { get; set; }
        public int LocationId { get; set; }
        public string Login { get; set; }
    }

}
