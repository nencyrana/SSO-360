namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.LoadCalendarData
{
    public class LoadCalendarDataResult
    {
        public List<SupplierArrivalGridResult> SupplierArrivalList { get; set; }
        public DateTime? FirstDayToDisplay { get; set; }
    }
    public class FirstDayOfWeekResult
    {
        public DateTime StartDay { get; set; }
    }
    public class SupplierArrivalGridResult
    {
        public int SupplierArrivalId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int WarehouseId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int PaletteCount { get; set; }
        public string SupplierName { get; set; }
        public int PackCount { get; set; }
    }
}
