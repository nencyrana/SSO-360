using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.SetOrderLock
{
    public class SetOrderLockHandler(IOrderService orderService, ILogger<SetOrderLockHandler> logger,IHelperService helperService)
        : IRequestHandler<SetOrderLockCommand, Result>
    {
        public async Task<Result> Handle(SetOrderLockCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string lockCode = command.LockCode == "0" ? "1" : "0";
                Result result = await orderService.SetOrderLockAsync(command.OrderNumber,
                    lockCode, ctx: cancellationToken);
                return result;
            }, logger);
        }
    }


}
