using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetOrderStates
{
    public class GetOrderStatesHandler(IQuickAccessService quickAccessService,IHelperService helperService, ILogger<GetOrderStatesHandler> logger)
        : IRequestHandler<GetOrderStatesQuery, Result>
    {
        public async Task<Result> Handle(GetOrderStatesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrderStatesResult> result = await quickAccessService.GetOrderStatesAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
