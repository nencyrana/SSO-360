using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetBundleContent
{


    public class GetProductTabsInformationResult
    {
        public ProductResult ProductInformation { get; set; }
        public List<GetOrdersForProductResult> GetOrdersForProductResult { get; set; }
        public List<GetProductVariantResult> GetProductVariantResult { get; set; }
        public List<GetBundleContentResult> GetBundleContentResult { get; set; }
    }

    public class GetOrdersForProductResult
    {
        public string OrderState { get; set; }
        public string? CustomerName { get; set; }
        public decimal ItemPrice { get; set; }
        public int Quantity { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
    }
    public class GetProductVariantResult
    {
        public int ProductVariantId
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public string ProductVariantCode
        {
            get; set;
        }
        public string Label
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
    }
    public class GetBundleContentResult
    {
        public string Code
        {
            get; set;
        }
        public string ProductCode
        {
            get; set;
        }
        public int Quantity
        {
            get; set;
        }
    }
}
