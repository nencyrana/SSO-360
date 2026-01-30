using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.CancelPack;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelPacks
{
    public class CancelPacksHandler(IOrderService orderService, ILogger<CancelPackHandler> logger,IHelperService helperService) : IRequestHandler<CancelPacksCommand, Result>
    {
        public async Task<Result> Handle(CancelPacksCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderService.CancelPacksAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
