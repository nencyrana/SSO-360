namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class SortingLocationRequest
    {
        public int SortingLocationId { get; set; }
        public string FurnitureCode { get; set; }
        public string Code { get; set; }
        public int? BurstId { get; set; }
        public string? OrderNumber { get; set; }
        public int? CustomerId { get; set; }
        public string? BoxNumber { get; set; }
        public string? Login { get; set; }
    }
    public class SortingLocationRetailResult
    {
        public int? SortingLocationRetailId { get; set; }
        public int SortingLocationId { get; set; }
        public string? ProductCode { get; set; }
        public string? BarCode { get; set; }
        public string? BarCodeInternal { get; set; }
        public string? ExternalCode { get; set; }
        public string? Label { get; set; }
        public int? ProductType { get; set; }
        public int? RemainingQuantity { get; set; }
        public int? TotalQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int? CustomerId { get; set; }
    }
    public class AllocateLocationToBoxRequest
    {
        public int CustomerId { get; set; }
        public int BurstId { get; set; }
        public string Bac { get; set; }
        public string Emplacement { get; set; }
        public bool GenerateModel { get; set; }

    }
}
