using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange
{
    public class HandleLotChangeCommand: IRequest<Result>
    {
        public string Lot { get; set; }
        public string Date { get; set; }
        public string? ProductLotCode { get; set; }
        public string Number { get; set; }
        public string ProductCode { get; set; }
    }
}
