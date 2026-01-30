using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack
{
    public class GetControlPackQuery: IRequest<Result>
    {
        public string BoxNumber { get; set; }
        public string? ProductCode { get; set; }
    }
}
