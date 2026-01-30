using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetLinkedOrders
{
    public class GetLinkedOrdersHandler(IOrderService orderService, ILogger<GetLinkedOrdersHandler> logger, IMessageService messageService,IHelperService helperService) : IRequestHandler<GetLinkedOrdersQuery, Result>
    {
        public async Task<Result> Handle(GetLinkedOrdersQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrdersResult> result = await orderService.GetLinkedOrdersAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
