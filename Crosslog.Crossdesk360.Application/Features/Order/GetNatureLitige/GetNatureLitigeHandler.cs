using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige
{
    public class GetNatureLitigeHandler(IOrderService orderService, ILogger<GetNatureLitigeHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<GetNatureLitigeQuery, Result>
    {
        public async Task<Result> Handle(GetNatureLitigeQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetNatureLitigeResult result = await orderService.GetNatureLitigeAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
