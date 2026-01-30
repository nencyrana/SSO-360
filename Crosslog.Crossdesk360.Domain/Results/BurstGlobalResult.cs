namespace Crosslog.Crossdesk360.Domain.Results
{
    public class BurstGlobalResult
    {
        public int BurstGlobalId { get; set; }
        public string ShowProductNameOnPreparing { get; set; }
        public string ProductName { get; set; }
        public int WarehouseId { get; set; }
        public int BurstGlobalGroupId { get; set; }
        public int CustomerId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public int ProductId { get; set; }
        public int? ProductLotId { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public string ExternalCode { get; set; }
        public string CustomerCode { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public string ParcelBarCode { get; set; }
        public int ProcessType { get; set; }
        public int Doubloon { get; set; }
        public int State { get; set; }
        public int Quantity { get; set; }
        public int PickingBlocked { get; set; }
        public string PickingLogin { get; set; }
        public string CarrierCode { get; set; }
        public DateTime PickingTime { get; set; }
        public DateTime OrderLaunchDate { get; set; }
        public string CustomerGroupNames { get; set; }
        public string[] EANList { get; set; }
        public string EANListStr { get; set; }
        public string DetailLabel { get; set; }
        public string DetailValue { get; set; }
        public string MustScanStockSupportRamasseMono { get; set; }
    }
}
