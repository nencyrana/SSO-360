namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class GenerateOrderDocumentRequest
    {
        public int CustomerId { get; set; }
        public Guid CustomerGuid { get; set; }
        public string OrderNumberBurstDocking { get; set; }
        public bool InvoiceInternationalBlocked { get; set; }
        public List<string> InvoiceParameters { get; set; }
        public List<string> DeliveryNoteParameters { get; set; }
        public List<string> ReturnNoteParameters { get; set; }
    }
}
