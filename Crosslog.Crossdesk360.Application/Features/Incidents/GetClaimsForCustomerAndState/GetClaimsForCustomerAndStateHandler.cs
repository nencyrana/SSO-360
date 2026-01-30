using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList;
using Crosslog.Crossdesk360.Application.Features.Incidents.LoadReport;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomerAndState
{
    public class GetClaimsForCustomerAndStateHandler(IIncidentService incidentService,
        IUserContext userContext,
        ILogger<GetClaimListHandler> logger,
        IHelperService helperService) : IRequestHandler<GetClaimsForCustomerAndStateQuery, Result>
    {
        public async Task<Result> Handle(GetClaimsForCustomerAndStateQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<ClaimByStateResult> result = await incidentService.GetClaimsForCustomerAndStateAsync(customerId, query.State, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
