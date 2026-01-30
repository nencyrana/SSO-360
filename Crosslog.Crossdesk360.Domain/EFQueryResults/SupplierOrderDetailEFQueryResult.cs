namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class SupplierOrderDetailEFQueryResult
    {
        public int SupplierOrderId { get; set; }
        public string? OrderNumber { get; set; }
        public int? CustomsDeclarationId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Comment { get; set; }
        public DateTime? OrderedDate { get; set; }
        public DateTime? ArrivalDate { get; set; }
        public string? DeliveryOrderNumber { get; set; }
        public string? ExternalOrderNumber { get; set; }
        public string? DeliveryOrderState { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? SupplierName { get; set; }
        public string? State { get; set; }
        public string? Label { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int TotalOrderedQuantity { get; set; }
    }
}
