using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetNewGroupNumber
{
    public class GetNewGroupNumberCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string PrinterName { get; set; }
        public string LotCode { get; set; }
        public int EventStock { get; set; }
        public string EventSource { get; set; }
        public string ProductVariantCode { get; set; }
        public LigneCommandeFournisseurEntity CurrentLigneCommandeFournisseur { get; set; }
    }
}
