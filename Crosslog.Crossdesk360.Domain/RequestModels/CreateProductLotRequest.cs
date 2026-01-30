namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class CreateProductLotRequest
    {
        public string ProductCode { get; set; }
        public string LotReference { get; set; }
        public DateTime? Date { get; set; }
        public int CustomerId { get; set; }
        public int QuantityPicking { get; set; }
        public int QuantityReserve { get; set; }
        public int QuantityRebut { get; set; } = 0;
    }
}
