using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrderLinesPartial
{
    public class GetOrderLinesPartialHandler(ILogger<GetOrderLinesPartialHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<GetOrderLinesPartialQuery, Result>
    {
        public async Task<Result> Handle(GetOrderLinesPartialQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrderLinesPartialResult> orders = await orderManagementService.GetOrderLinesPartialAsync(query, cancellationToken);
                return Result.Success(orders);
            }, logger);
        }
    }
}
