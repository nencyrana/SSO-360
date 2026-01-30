using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelPack
{
    public class CancelPackHandler(IOrderService orderService,
        IHelperService helperService,
        ILogger<CancelPackHandler> logger) : IRequestHandler<CancelPackCommand, Result>
    {
        public async Task<Result> Handle(CancelPackCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.CancelPackAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
