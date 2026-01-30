namespace Crosslog.Crossdesk360.Domain.Results
{
    public class LocationMobileResult
    {
        #region Propriété
        public int LocationId { get; set; }
        public string Code { get; set; }
        public string? BarCode { get; set; }
        public string Type { get; set; }
        public int? CustomerId { get; set; }
        public int? WarehouseId { get; set; }
        public string? ProductCode { get; set; }
        public string? Sector { get; set; }
        public int? PickingOrder { get; set; }
        public int Quantity { get; set; }
        public int CustomsDeclarationId { get; set; }
        public int CustomsClearanceId { get; set; }
        public int QuantityZone { get; set; }
        public int QuantityVariant
        {
            get; set;
        }
        public int QuantityPicking
        {
            get; set;
        }
        public int ReservedQuantity { get; set; }
        public int TransfertQuantity { get; set; }
        public DateTime UpdatedDate { get; set; }
        public int Reserve { get; set; }
        public string IsPicking { get { return Reserve == 0 ? "Oui" : "Non"; } }
        public int Full { get; set; }
        public int ProductLotId { get; set; }
        public string? ProductLotCode { get; set; }
        public int ProductVariantId { get; set; }
        public string? ProductVariantCode { get; set; }
        public int ZoneDynamicId { get; set; }
        public int ZoneId { get; set; }
        public int MasterZoneDynamicId { get; set; }
        public DateTime? ExpiredDate { get; set; }
        #endregion

    }
    public class LocationHistoryResult
    {
        public string Code { get; set; }
        public string Type { get; set; }
    }

}
