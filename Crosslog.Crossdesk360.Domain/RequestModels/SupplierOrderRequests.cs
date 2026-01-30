namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class SupplierOrderRequests
    {
        public class SupplierOrderEventRequest
        {
            public int CustomerId { get; set; }
            public string OrderNumber { get; set; } = string.Empty;
            public string EventCode { get; set; } = string.Empty;
            public string Login { get; set; } = string.Empty;
            public string Comment { get; set; } = string.Empty;
            public string OrderState { get; set; } = string.Empty;
        }
    }
}
