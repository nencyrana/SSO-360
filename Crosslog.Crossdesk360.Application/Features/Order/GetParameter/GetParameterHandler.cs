using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetParameter
{
    public class GetParameterHandler(ILogger<GetParameterHandler> logger,
        IHelperService helperService,
        IOrderService orderService) : IRequestHandler<GetParameterQuery, Result>
    {
        public async Task<Result> Handle(GetParameterQuery query, CancellationToken ctx)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await orderService.GetParameterAsync(query, ctx);
            }, logger);

        }
    }
}
