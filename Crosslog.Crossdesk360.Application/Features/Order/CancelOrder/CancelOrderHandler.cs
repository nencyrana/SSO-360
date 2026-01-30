using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelOrder
{
    public class CancelOrderHandler(IOrderService orderService, ILogger<CancelOrderHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<CancelOrderCommand, Result>
    {
        public async Task<Result> Handle(CancelOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.CancelOrderAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
