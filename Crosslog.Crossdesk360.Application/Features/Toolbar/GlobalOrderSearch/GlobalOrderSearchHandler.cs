using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Toolbar.GlobalOrderSearch
{
    public class GlobalOrderSearchHandler(ILogger<GlobalOrderSearchHandler> logger,
        IToolsService toolsService,
        IHelperService helperService) : IRequestHandler<GlobalOrderSearchQuery, Result>
    {
        public async Task<Result> Handle(GlobalOrderSearchQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GlobalOrderSearchResult> orders = await toolsService.GlobalOrderSearchAsync(query, cancellationToken);

                return Result.Success(orders);
            }, logger);
        }
    }
}
