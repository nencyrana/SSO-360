using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.AnonymizeCustomerOrder
{
    public class AnonymizeCustomerOrderHandler(IOrderService orderService, ILogger<AnonymizeCustomerOrderHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<AnonymizeCustomerOrderCommand, Result>
    {
        public async Task<Result> Handle(AnonymizeCustomerOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderService.AnonymizeCustomerOrderAsync(command.OrderNumber, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
