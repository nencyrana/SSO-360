namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class GenerateOrderGroupRequest
    {
        public int CustomerId { get; set; }
        public int? SupplierArrivalRetailId { get; set; }
        public List<string> SupplierOrderNumbers { get; set; } = new();
        public int ParcelCount { get; set; }
        public string PrinterName { get; set; } = string.Empty;
        public string PrinterUrl { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }
}
