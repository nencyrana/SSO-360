using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.ProduitAnomalie
{
    public class ProduitAnomalieCommand: IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string BoxNumber { get; set; }
        public int ControlState { get; set; }
    }
}
