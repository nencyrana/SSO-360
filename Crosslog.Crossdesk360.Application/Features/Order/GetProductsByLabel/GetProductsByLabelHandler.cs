using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddOrderLine
{
    public class GetProductsByLabelHandler(IOrderService orderService, ILogger<GetProductsByLabelHandler> logger,IHelperService helperService) : IRequestHandler<GetProductsByLabelQuery, Result>
    {
        public async Task<Result> Handle(GetProductsByLabelQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<OrderLineResult> result = await orderService.GetProductsByLabelAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
