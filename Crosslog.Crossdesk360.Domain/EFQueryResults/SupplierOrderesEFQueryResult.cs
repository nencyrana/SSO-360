namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class SupplierOrderesEFQueryResult
    {
        public string? DeliveryOrderState { get; set; }
        public string? OrderNumber { get; set; }
        public string? SupplierName { get; set; }
        public string? State { get; set; }
        public string? StateLabel { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? OrderedDate { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int ToleratedRetailCount { get; set; }
        public int TotalOrderedQuantity { get; set; }
        public int TotalQuantity { get; set; }
        public string? ReceptionTolerance { get; set; }
    }
}
