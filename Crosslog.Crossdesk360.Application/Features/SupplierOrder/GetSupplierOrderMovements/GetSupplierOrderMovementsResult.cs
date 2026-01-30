namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements
{
    public class GetSupplierOrderMovementsResult
    {
        public string? Label { get; set; }
        public int State { get; set; }
        public string? CreatedLogin { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Code { get; set; }
        public int SupplierOrderEventId { get; set; }
        public int OrderNumber { get; set; }
    }
}
