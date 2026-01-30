using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetLogisticProcedures
{
    public class GetLogisticProceduresHandler(IOrderService orderService, ILogger<GetLogisticProceduresHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<GetLogisticProceduresQuery, Result>
    {
        public async Task<Result> Handle(GetLogisticProceduresQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<LogisticProcedureResult> result = await orderService.GetLogisticProceduresAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
