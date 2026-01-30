namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class LocaltionEFQueryResult
    {
        public int LocationId { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public int CustomerId { get; set; }
        public int WarehouseId { get; set; }
        public string? ProductCode { get; set; }
        public string? Sector { get; set; }
        public int? PickingOrder { get; set; }
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int TransfertQuantity { get; set; }
        public string? UpdatedLogin { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int Reserve { get; set; }
        public int Full { get; set; }
        public int? ProductLotId { get; set; }
        public int? ProductVariantId { get; set; }
        public int? ZoneId { get; set; }
        public int? ZoneDynamicId { get; set; }
        public decimal? Ratio { get; set; }
        public int? CustomsDeclarationId { get; set; }
        public int? CustomsClearanceId { get; set; }
        public DateTime? OrderedDate { get; set; }
        public string? ProductLotCode { get; set; } 

        // --- MasterZoneDynamic (MZD.*) ---
        public int MasterZoneDynamicId { get; set; }
        public string? MasterZoneCode { get; set; }
        public int MasterWarehouseId { get; set; } 

        // --- Extra selected ---
        public DateTime? ExpiredDate { get; set; }
        public int? QuantityVariant { get; set; }
    }
}
