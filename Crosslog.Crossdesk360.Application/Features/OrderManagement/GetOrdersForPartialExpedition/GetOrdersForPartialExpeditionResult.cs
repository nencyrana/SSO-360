namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition
{
    public class GetOrdersForPartialExpeditionResult
    {
        public string OrderNumber { get; set; }
        public string CorporateName { get; set; }
        public string LastName { get; set; }
        public string PostalCode { get; set; }
        public string CarrierName { get; set; }
        public string StateCode { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public string Currency { get; set; }
        public string BrandCode { get; set; }
        public string PartialExpedition { get; set; }
    }
}
