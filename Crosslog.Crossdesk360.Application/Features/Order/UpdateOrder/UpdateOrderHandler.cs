using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder
{
    public class UpdateOrderHandler(IOrderService orderService,
        ILogger<UpdateOrderHandler> logger,
        IMessageService messageService,
        IHelperService helperService)
        : IRequestHandler<UpdateOrderCommand, Result>
    {
        public async Task<Result> Handle(UpdateOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await orderService.UpdateOrderAsync(command, cancellationToken);
               return result ? Result.Success(await messageService.GetLocalizedMessageAsync(SuccessResult.OrderSaved)) : Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNotSaved, cancellationToken));
            }, logger);
        }
    }
}
