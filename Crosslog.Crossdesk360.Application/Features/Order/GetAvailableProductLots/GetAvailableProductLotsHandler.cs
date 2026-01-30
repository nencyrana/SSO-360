using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetAvailableProductLots
{
    public class GetAvailableProductLotsHandler(IOrderService orderService, ILogger<GetAvailableProductLotsHandler> logger,IHelperService helperService) : IRequestHandler<GetAvailableProductLotsQuery, Result>
    {
        public async Task<Result> Handle(GetAvailableProductLotsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ProductLotResult> result = await orderService.GetAvailableProductLotsAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
