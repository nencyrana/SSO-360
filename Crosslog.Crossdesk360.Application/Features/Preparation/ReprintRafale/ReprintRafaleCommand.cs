using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintRafale
{
    public class ReprintRafaleCommand : IRequest<Result>
    {
        public List<string>? ReprintRafaleList { get; set; }
    }
}
