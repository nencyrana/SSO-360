using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange
{
    public class HandleBoxNumberChangeCommand: IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string BoxNumber { get; set; }
        public string OrderNature { get; set; }
    }
}
