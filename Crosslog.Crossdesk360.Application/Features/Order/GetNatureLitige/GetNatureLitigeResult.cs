using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige
{
    public class GetNatureLitigeResult
    {
        public List<ClaimNature> TypeLitiges { get; set; }
        public List<CategoriesResult> Categories { get; set; }
        public List<ClaimDestinationResult> ClaimDestinatiom { get; set; }
    }
    public class CategoriesResult
    {
        public string Text { get; set; }
        public int Id { get; set; }
    }
    public class ClaimDestinationResult
    {
        public string Text { get; set; }
        public string Id { get; set; }
    }
}
