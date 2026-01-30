using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderNatures
{
    public class GetOrderNaturesHandler(IOrderNatureService orderNatureService,
        IHelperService helperService,
        ILogger<GetOrderNaturesHandler> logger, IMessageService messageService) : IRequestHandler<GetOrderNaturesQuery, Result>
    {
        public async Task<Result> Handle(GetOrderNaturesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrderNaturesResult> result = await orderNatureService.GetOrderNaturesAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
