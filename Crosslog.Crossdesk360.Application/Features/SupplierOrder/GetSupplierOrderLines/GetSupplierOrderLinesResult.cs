namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines
{
    public class GetSupplierOrderLinesResult
    {
        public string? Code { get; set; }
        public string? LotCode { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public string? Label { get; set; }
        public int InitialQuantity { get; set; }
        public int CurrentQuantity { get; set; }
        public int? OrderedQuantity { get; set; }
        public string? BarCode { get; set; }
        public string? Supplier { get; set; }
        public string? ExternalCode { get; set; }
        public int TaxCode { get; set; }
        public decimal? UnitPrice { get; set; }
        public productSerialNumberEntity[]? ProductSerialNumbers { get; set; }
    }

    public class productSerialNumberEntity
    {
        public string ProductCode
        {
            get; set;
        }
        public int ProductId
        {
            get; set;
        }
        public string SerialNumber
        {
            get; set;
        }
        public string SupplierOrder
        {
            get; set;
        }
        public int SupplierOrderId
        {
            get; set;
        }
        public string StockState
        {
            get; set;
        }
        public int StockStateId
        {
            get; set;
        }
        public string SerialNumberInternalState
        {
            get; set;
        }
        public int SerialNumberInternalStateId
        {
            get; set;
        }
        public DateTime CreatedDate
        {
            get; set;
        }
        public string CreatedLogin
        {
            get; set;
        }
        public DateTime LastModifDate
        {
            get; set;
        }
        public string LastModifLogin
        {
            get; set;
        }
    }

}
