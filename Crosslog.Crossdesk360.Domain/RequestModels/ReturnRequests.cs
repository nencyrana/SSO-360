namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class ReturnRequests
    {
        public class GetNewGroupNumberRequest
        {
            public int CustomerId { get; set; }
            public string ProductCode { get; set; }
            public string PrinterName { get; set; }
            public string PrinterUrl { get; set; }
            public string LotCode { get; set; }
            public string Login { get; set; }
            public int EventStock { get; set; }
            public string EventSource { get; set; }
            public string ProductVariantCode { get; set; }
        }
    }
}
