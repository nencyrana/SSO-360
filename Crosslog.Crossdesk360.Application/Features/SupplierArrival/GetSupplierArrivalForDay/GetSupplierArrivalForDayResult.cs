namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForDay
{

    public class SupplierArrivalResult
    {
        public int WarehouseId { get; set; }
        public string? CustomerName { get; set; }
        public string? SupplierOrderReference { get; set; }
        public string? CustomerCode { get; set; }
        public int PackCount { get; set; }
        public int State { get; set; }
        public string? SupplierName { get; set; }
        public string? RDVComment { get; set; }
        public int SupplierArrivalId { get; set; }
        public int SupplierArrivalContactId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CustomerId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int PaletteCount { get; set; }
        public string? ContactName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Comment { get; set; }
        public string? CustomerGroupNames { get; set; }
    }
}
