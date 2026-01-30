using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.AffectTemporaryPack
{
    public class AffectTemporaryPackCommand: IRequest<Result>
    {
        public int TemporaryPackId { get; set; }
        public int PackNumber { get; set; }
        public string OrderNumber { get; set; }
        public string? ProductCode { get; set; }
    }
}
