namespace Crosslog.Crossdesk360.Domain.Results
{
    public class SupplierOrderLineResult
    {
        public string? Number { get; set; }
        public int SupplierOrderRetailId { get; set; }
        public string? ProductCode { get; set; }
        public string? ProductLotCode { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public string? ProductCodeInfo { get; set; }
        public int? Quantity { get; set; }
        public int? CurrentQuantity { get; set; }
        public int? CrossdockingQuantity { get; set; }
        public int? PickingQuantity { get; set; }
        public int? ResupplyThreshold { get; set; }
        public int? ReceptionReserveQuantity { get; set; }
        public int? ReceptionQuantity { get; set; }
        public string? ProductLabel { get; set; }
        public string? PickingSector { get; set; }
        public int? ProductAssortmentId { get; set; }
        public string? ProductUrl { get; set; }
        public decimal? ProductStockRatio { get; set; }
        public decimal? ProductWeight { get; set; }
        public decimal? ProductWeightCustomer { get; set; }
        public string? ProductBarCode { get; set; }
        public string? ProductExternalCode { get; set; }
        public string? ProductBarInternalCode { get; set; }
        public string? Description { get; set; }
        public bool ProductHaveLot { get; set; }
        public int? ProductCategory { get; set; }
        public string? ProductLocationType { get; set; }
        public int? ProductBillingType { get; set; }
        public List<LocationMobileEntity> Locations { get; set; }
    }
    public class LocationMobileEntity
    {
        public int LocationId { get; set; }
        public string? Code { get; set; }
        public string? BarCode { get; set; }
        public string? Type { get; set; }
        public int? CustomerId { get; set; }
        public int? WarehouseId { get; set; }
        public string? ProductCode { get; set; }
        public string? Sector { get; set; }
        public int? PickingOrder { get; set; }
        public int? Quantity { get; set; }
        public int CustomsDeclarationId { get; set; }
        public int CustomsClearanceId { get; set; }
        public int QuantityZone { get; set; }
        public int QuantityVariant { get; set; }
        public int QuantityPicking { get; set; }
        public int ReservedQuantity { get; set; }
        public int TransfertQuantity { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int? Reserve { get; set; }
        public string IsPicking { get { return Reserve == 0 ? "Oui" : "Non"; } }
        public int? Full { get; set; }
        public int ProductLotId { get; set; }
        public string? ProductLotCode { get; set; }
        public int ProductVariantId { get; set; }
        public string? ProductVariantCode { get; set; }
        public int ZoneDynamicId { get; set; }
        public int ZoneId { get; set; }
        public int MasterZoneDynamicId { get; set; }
        public DateTime? ExpiredDate { get; set; }
    }
    public class SupplierOrderRetailResult
    {
        public string? Comment { get; set; }
        public List<SupplierOrderLineResult> Lines { get; set; } = [];
    }
}
