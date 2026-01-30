using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates
{
    public class GetOrderStatesForSearchHandler(IQuickAccessService quickAccessService,IHelperService helperService, ILogger<GetOrderStatesForSearchHandler> logger) : IRequestHandler<GetOrderStatesForSearchQuery, Result>
    {
        public async Task<Result> Handle(GetOrderStatesForSearchQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrderStatesResult> result = await quickAccessService.GetOrderStatesForSearchCacheAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
