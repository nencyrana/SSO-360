using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.UpdateProductionStatus
{
    public class ProductionStatusHandler(IMenuService menuService,
        ILogger<ProductionStatusHandler> logger,
        IHelperService helperService) : IRequestHandler<ProductionStatusCommand, Result>
    {
        public async Task<Result> Handle(ProductionStatusCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await menuService.UpdateProductionStatusAsync(command, cancellationToken);
            }, logger);
        }
    }
}
