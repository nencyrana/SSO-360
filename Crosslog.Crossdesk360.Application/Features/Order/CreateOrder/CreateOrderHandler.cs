using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.CreateOrder
{
    public class CreateOrderHandler(IOrderService orderService,
        ILogger<CreateOrderHandler> logger,
        IHelperService helperService,
        IMessageService messageService)
        : IRequestHandler<CreateOrderCommand, Result>
    {
        public async Task<Result> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await orderService.CreateOrderAsync(command, cancellationToken);
                return result ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.OrderSaved)): Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNotSaved, cancellationToken));
            }, logger);
        }
    }
}
