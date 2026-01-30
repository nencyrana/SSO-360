using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.CheckArrivalState
{
    public class CheckArrivalStateQuery: IRequest<Result>
    {
        public int ArrivalId { get; set; }
    }
}
