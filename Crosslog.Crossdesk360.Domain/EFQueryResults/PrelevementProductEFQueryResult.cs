namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class PrelevementProductEFQueryResult
    {
        public int? BurstModelId { get; set; }
        public string? Model { get; set; }
        public int Quantity { get; set; } = 0;
        public int? LocationCount { get; set; }
        public string? Login { get; set; }
    }
    public class BurstModelRetailEFQueryResult
    {
        public string? ProductCode { get; set; }
        public string? BarCode { get; set; }
        public string? BarCodeInternal { get; set; }
        public string? ExternalCode { get; set; }
        public string? ProductName { get; set; }
        public string? Zone { get; set; }
        public string? Sector { get; set; }
        public string? Location { get; set; }
        public short? Quantity { get; set; }
        public short? PickedQuantity { get; set; }
        public int BurstId { get; set; }
        public string? OrderNumber { get; set; }
    }
}
