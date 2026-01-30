namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById
{
    public class GetSupplierArrivalByIdResult
    {
        public int SupplierArrivalId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime? ActionDate { get; set; }
        public int PaletteCount { get; set; }
        public string SupplierName { get; set; }
        public int PackCount { get; set; }
        public int State { get; set; }
        public string? Comment { get; set; }
        public string? SupplierOrderReference { get; set; }
    }
}
