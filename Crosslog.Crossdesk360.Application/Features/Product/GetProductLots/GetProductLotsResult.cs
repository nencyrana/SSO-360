namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductLotCode
{
    public class GetProductLotsResult
    {
        public DateTime ExpirationDate
        {
            get; set;
        }
        public string ProductLotCode
        {
            get; set;
        }
        public int LeftQuantity
        {
            get; set;
        }
    }
}
