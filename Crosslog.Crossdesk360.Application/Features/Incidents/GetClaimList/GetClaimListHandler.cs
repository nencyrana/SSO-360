using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimList
{
    public class GetClaimListHandler(IIncidentService incidentService,IHelperService helperService,
        IUserContext userContext,
        ILogger<GetClaimListHandler> logger) : IRequestHandler<GetClaimListQuery, Result>
    {
        public async Task<Result> Handle(GetClaimListQuery command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await incidentService.GetClaimListAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
            
        }
    }
}
