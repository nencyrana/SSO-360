namespace Crosslog.Crossdesk360.Application.Features.Order.GetPackProductDetail
{
    public class GetPackProductDetailResult
    {
        public string PackNumber { get; set; }
        public string? Size { get; set; }
        public List<PackDetailProducts> Product { get; set; }
    }

    public class PackDetailProducts
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Model { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public int Quantity { get; set; }
    }
}
