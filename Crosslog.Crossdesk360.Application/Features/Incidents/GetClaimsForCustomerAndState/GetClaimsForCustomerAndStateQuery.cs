using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomerAndState
{
    public class GetClaimsForCustomerAndStateQuery : IRequest<Result>
    {
        public int State {  get; set; }
    }
}
