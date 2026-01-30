using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel
{
    public class GenerateReturnLabelResult
    {
        public List<PackResult> Packs { get; set; }
        public byte[] Document {  get; set; }
    }

    public class GenerateReturnParcelFileResult
    {
        public string FileName { get; set; }
        public List<PackResult> Packs { get; set; }
    }
}
