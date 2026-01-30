using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrders
{
    public class GetOrdersHandler(IOrderService orderService, ILogger<GetOrdersHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<GetOrdersQuery, Result>
    {
        public async Task<Result> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrdersResult> result = await orderService.GetOrdersAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
