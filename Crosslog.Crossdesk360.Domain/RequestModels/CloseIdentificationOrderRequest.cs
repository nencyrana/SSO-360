namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class CloseIdentificationOrderRequest
    {
        public int CustomerId { get; set; }
        public Guid CustomerGuid { get; set; }
        public string OrderNumber { get; set; }
        public string Login { get; set; }
        public string MailRecipient { get; set; }
        public string DeliveryNote { get; set; }
        public int DeliveryOrderState { get; set; }
    }
}
