using Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.UpdateControlPack
{
    public class UpdateControlPackCommand: IRequest<Result>
    {
        public ControlPackResult ControlPack { get; set; }
        public bool Global { get; set; }
        public string? ProductCode { get; set; }
        public bool IsDatabind { get; set; }
    }
}
