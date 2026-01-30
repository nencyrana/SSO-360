using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using static Crosslog.Crossdesk360.Domain.Results.ReceptionResults;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GenerateOrderingGroup
{
    public class GetCommandeFournisseurListResult
    {
        public List<CommandeFournisseurResult> Orders { get; set; } = new();
        public List<LigneCommandeFournisseurEntity> RetailLines { get; set; } = new();
    }
}
