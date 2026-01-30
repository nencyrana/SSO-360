using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Get
{
    public class GetMenusHandler(IMenuService menuService,
        IHelperService helperService,
        ILogger<GetMenusHandler> logger) : IRequestHandler<GetMenusQuery, Result>
    {
        public async Task<Result> Handle(GetMenusQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await menuService.GetMenusByRoleAsync(query, cancellationToken);
            }, logger);
        }
    }
}
