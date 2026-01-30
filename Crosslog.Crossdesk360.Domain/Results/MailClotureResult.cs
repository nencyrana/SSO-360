namespace Crosslog.Crossdesk360.Domain.Results
{
    public class MailClotureResult
    {
        public string OrderNumber { get; set; }
        public string SupplierName { get; set; }
        public string ProductCode { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public string State { get; set; }
    }
}
