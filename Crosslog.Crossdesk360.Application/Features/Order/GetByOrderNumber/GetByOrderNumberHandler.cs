using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber
{
    public class GetByOrderNumberHandler(ILogger<GetByOrderNumberHandler> logger, IOrderService orderService,IHelperService helperService) : IRequestHandler<GetByOrderNumberQuery, Result>
    {
        public async Task<Result> Handle(GetByOrderNumberQuery query, CancellationToken ctx)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var customerOrder = await orderService.GetCustomerOrderAsync(query, ctx);
                return Result.Success(customerOrder);
            }, logger);
        }
    }
}
