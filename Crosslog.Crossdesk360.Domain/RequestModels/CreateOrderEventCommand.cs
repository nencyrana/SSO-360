namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class CreateOrderEventCommand
    {
        public string OrderNumber { get; set; }
        public string EventCode { get; set; }
        public string Comment { get; set; }
        public string OrderState { get; set; }
        public string LockCode { get; set; }
        public DateTime? Date { get; set; }
    }
}
