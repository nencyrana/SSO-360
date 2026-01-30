namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer
{
    public class GetTrucksResult
    {
        public bool HasTrackingRights { get; set; }
        public List<TruckResult> Trucks { get; set; }
    }
    public class TruckResult
    {
        public int TruckId { get; set; }
        public int? WarehouseId { get; set; }
        public string CollectName { get; set; }
        public DateTime CreatedDate { get; set; }
        public int State { get; set; }
        public int Type { get; set; }
        public string? LicencePlate { get; set; }
        public string? SealNumber { get; set; }
        public string? DocumentId { get; set; }
        public DateTime? DeclaredDate { get; set; }
        public DateTime? FinishDeclareDate { get; set; }
    }
}
