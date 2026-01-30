namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class OrderMonoRetailRequest
    {
        public int WarehouseId { get; set; }
        public string ProductCode { get; set; }
        public int? PreparationZoneId { get; set; }
        public List<string>? ExceptOrderNumbers { get; set; }
    }
}
