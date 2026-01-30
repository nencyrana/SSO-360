using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderLitiges
{
    public class GetOrderLitigesHandler(IOrderService orderService,
        IHelperService helperService,
        ILogger<GetOrderLitigesHandler> logger) : IRequestHandler<GetOrderLitigesQuery, Result>
    {
        public async Task<Result> Handle(GetOrderLitigesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await orderService.GetOrderLitigesAsync(query.OrderNumber, cancellationToken);
                return Result.Success(result);
            }, logger);

        }
    }
}
