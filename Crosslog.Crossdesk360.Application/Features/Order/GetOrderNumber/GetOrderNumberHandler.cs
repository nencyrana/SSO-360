using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderNumber
{
    public class GetOrderNumberHandler(IOrderService orderService,
        ILogger<GetOrderNumberHandler> logger,
        IHelperService helperService) : IRequestHandler<GetOrderNumberQuery, Result>
    {
        public async Task<Result> Handle(GetOrderNumberQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int count = await orderService.GetOrderNumberAsync(query, cancellationToken);
                return Result.Success(count);
            }, logger);
        }
    }
}
