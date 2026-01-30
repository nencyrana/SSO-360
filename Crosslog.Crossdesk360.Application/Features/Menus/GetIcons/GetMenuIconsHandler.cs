using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.GetIcons
{
    public class GetMenuIconsHandler(IMenuService menuService, ILogger<GetMenuIconsHandler> logger, IHelperService helperService) : IRequestHandler<GetMenuIconsQuery, Result>
    {
        public async Task<Result> Handle(GetMenuIconsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetMenuIconsResult> result = await menuService.GetMenuIconsAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
