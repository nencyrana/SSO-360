using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetCarrierReturn
{
    public class GetCarrierReturnHandler(IOrderCarrierService orderCarrierService,
        ILogger<GetCarrierReturnHandler> logger,
        IHelperService helperService) : IRequestHandler<GetCarrierReturnQuery, Result>
    {
        public async Task<Result> Handle(GetCarrierReturnQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetOrders.StandardListResult> result = await orderCarrierService.GetCarrierReturnAsync(query.CountryCode, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
