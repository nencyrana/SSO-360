using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.DeclarePacks
{
    public class DeclarePacksCommand : IRequest<Result>
    {
        public string CollectName {  get; set; }
        public string PrinterParcelName {  get; set; }
        public string PrinterDocumentName {  get; set; }
    }
}
