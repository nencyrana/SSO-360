using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList
{
    public class GetClaimListQuery: IRequest<Result>
    {
        public string TreatmentCode { get; set; } = string.Empty;
    }
}
