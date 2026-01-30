namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    //public class PickingInfoEFQueryResult
    //{
    //    public string ProductCode { get; set; }
    //    public string ProductName { get; set; }
    //    public string DetailLabel { get; set; }
    //    public string DetailValue { get; set; }
    //    public string ShowProductNameOnPreparing { get; set; }
    //    public bool PickingBlocked { get; set; }
    //    public string ExternalCode { get; set; }
    //    public string BarCode { get; set; }
    //    public string BarCodeInternal { get; set; }
    //    public string ProductVariantLabel { get; set; }
    //    public int? ProductVariantQuantity { get; set; }
    //    public bool LotManaged { get; set; }
    //    public bool SerialNumberManagement { get; set; }
    //    public string PreparationInstruction { get; set; }
    //    public int LocationId { get; set; }
    //    public string Zone { get; set; }
    //    public string Sector { get; set; }
    //    public string Location { get; set; }
    //    public string PickingOrder { get; set; }
    //}

    public class PickingInfoBaseDto
    {
        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? DetailLabel { get; set; }
        public string? DetailValue { get; set; }
        public short PickingBlocked { get; set; } 
        public string ShowProductNameOnPreparing { get; set; }
    }

    public class PickingInfoEFQueryResult : PickingInfoBaseDto
    {
        public string ExternalCode { get; set; }
        public string? BarCode { get; set; }
        public string? BarCodeInternal { get; set; }
        public string? ProductVariantLabel { get; set; }
        public int? ProductVariantQuantity { get; set; }
        public int? LotManaged { get; set; }              
        public int SerialNumberManagement { get; set; }
        public int PreparationInstruction { get; set; } 
        public string Zone { get; set; }
        public string? Sector { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public string? PickingOrder { get; set; }
    }



    public class PickingInfoUpdatedEFQueryResult : PickingInfoBaseDto
    {
        public int LocationId { get; set; }
        public string? Location { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }
    }


}
