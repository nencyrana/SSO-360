using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateCommandeFournisseurProduct
{
    public class UpdateCommandeFournisseurProductCommand: IRequest<Result>
    {
        public LigneCommandeFournisseurEntity LigneCommandeFournisseur { get; set; } = new LigneCommandeFournisseurEntity();
    }
}
