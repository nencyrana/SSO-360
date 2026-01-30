namespace Crosslog.Crossdesk360.Domain.Results
{
    public class BurstRetailResult
    {
        public int BurstId { get; set; }
        public int OrderId { get; set; }
        public int BurstModelId { get; set; }
        public int CustomerId { get; set; }
        public int BurstRetailId { get; set; }
        public string ProductCode { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public string ExternalCode { get; set; }
        public int? LocationId { get; set; }
        public int Quantity { get; set; }
        public string OrderNumber { get; set; }
        public int SortedQuantity { get; set; }
        public int PickededQuantity { get; set; }
        public int ProductType { get; set; }
        public DateTime OrderDate { get; set; }
        public string CarrierType { get; set; }
        public bool MonoProduit { get; set; }
        public string ProcessType { get; set; }
        public int DeferredPreparation { get; set; }
        public int OrderLineId { get; set; }
        public short Priority { get; set; }
        public string CarrierCode { get; set; }
        public DateTime? RunLogisticDate;
        public int RunLogisticPriority;

        public LocationMobileResult Location;

        //public GlobalCustomer.Orderserialnumber[] Orderserialnumbers;
    }
}
