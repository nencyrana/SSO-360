using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleProductTextChange
{
    public class ProductTextChangeResponse
    {
        public ProductResult ProductResult { get; set; }
        public bool IsVerificationOpen { get; set; }
    }
}
