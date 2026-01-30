using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementSourceTextChange
{
    public class HandleEmplacementSourceTextChangeResponse
    {
       public LocationMobileResult locationMobileResult { get; set; }
       public List<ProductVariantResult> listProductVariantResult { get; set; } = new List<ProductVariantResult>();
       public ProductVariantResult? productVariantResultlocation { get; set; }
    }
}
