using Crosslog.Crossdesk360.Domain.EFQueryResults;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange
{
    public class ListeModeleRafaleChangeResult
    {
        public List<PrelevementProductEFQueryResult> Results { get; set; }
        public int ChangeCustomerId { get; set; }
    }
}
