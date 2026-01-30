using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition
{
    public class GetOrdersForPartialExpeditionHandler(ILogger<GetOrdersForPartialExpeditionHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<GetOrdersForPartialExpeditionQuery, Result>
    {
        public async Task<Result> Handle(GetOrdersForPartialExpeditionQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrdersForPartialExpeditionResult> orders = await orderManagementService.GetOrdersForPartialExpeditionAsync(query, cancellationToken);
                return Result.Success(orders);
            }, logger);
        }
    }
}