namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem
{
    public class GetSupplierArrivalInProblemResult
    {
        public int SupplierArrivalId { get; set; }
        public int RetailId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int WarehouseId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime ActionDate { get; set; }
        public int PaletteCount { get; set; }
        public string SupplierName { get; set; }
        public int PackCount { get; set; }
        public int State { get; set; }
        public string Comment { get; set; }
        public string CustomerGroupNames { get; set; }
    }
}