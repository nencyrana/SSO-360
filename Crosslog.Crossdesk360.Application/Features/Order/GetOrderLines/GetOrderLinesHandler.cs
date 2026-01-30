using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderLines
{
    public class GetOrderLinesHandler(IOrderSharedService orderSharedService, ILogger<GetOrderLinesHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<GetOrderLinesQuery, Result>
    {
        public async Task<Result> Handle(GetOrderLinesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<OrderLineResult> result = await orderSharedService.GetOrderLinesAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
