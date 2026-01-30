using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderEvents
{
    public class GetOrderEventsHandler(IOrderSharedService orderSharedService, ILogger<GetOrderEventsHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<GetOrderEventsQuery, Result>
    {
        public async Task<Result> Handle(GetOrderEventsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<EventResult> result = await orderSharedService.GetOrderEventsAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
