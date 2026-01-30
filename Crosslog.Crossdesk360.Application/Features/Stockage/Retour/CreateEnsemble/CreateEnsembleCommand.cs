using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateEnsemble
{
    public class CreateEnsembleCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string ReturnNumber { get; set; }
        public string PrinterName { get; set; }
    }
}
