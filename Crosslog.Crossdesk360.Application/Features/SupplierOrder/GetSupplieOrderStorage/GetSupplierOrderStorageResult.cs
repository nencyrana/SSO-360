namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage
{
    public class GetSupplierOrderStorageResult
    {
        public int SupplierArrivalId { get; set; }
        public int SupplierArrivalRetailId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal QuantityMovement { get; set; }
        public DateTime? SupplierArrivalRetailDate { get; set; }
        public DateTime? ActionDate { get; set; }
        public DateTime? Date { get; set; }
        public TimeSpan? Time { get; set; }
    }
}
