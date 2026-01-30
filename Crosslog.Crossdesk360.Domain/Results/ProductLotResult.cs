namespace Crosslog.Crossdesk360.Domain.Results
{
    public class ProductLotResult
    {
        public int ProductLotId { get; set; }
        public string CustomerName { get; set; }
        public string LocationCode { get; set; }
        public string ProductCode { get; set; }
        public string BarCode { get; set; }
        public string ProductName { get; set; }
        public string ProductLotCode { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiredDate { get; set; }
        public int CustomerId { get; set; }
        public int AvailableLotQuantity { get; set; }
        public int RequestedLotQuantity { get; set; }
    }
}
