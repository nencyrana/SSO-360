using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.GetById
{
    public class GetMenuByIdHandler(IMenuService menuService, ILogger<GetMenuByIdHandler> logger, IHelperService helperService) : IRequestHandler<GetMenuByIdQuery, Result>
    {
        public async Task<Result> Handle(GetMenuByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetMenuByIdResult? result = await menuService.GetMenuByIdAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
