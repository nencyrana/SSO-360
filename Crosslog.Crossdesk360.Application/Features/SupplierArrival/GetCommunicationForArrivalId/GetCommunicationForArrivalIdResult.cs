namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCommunicationForArrivalId
{
    public class GetCommunicationForArrivalIdResult
    {
        public int SupplierArrivalCommunicationId { get; set; }
        public int SupplierArrivalId { get; set; }
        public int CustomerId { get; set; }
        public int SupplierArrivalRetailId { get; set; }
        public string? Login { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? Type { get; set; }
        public string? Message { get; set; }
        public string? SupplierOrderReference { get; set; }
    }
}
