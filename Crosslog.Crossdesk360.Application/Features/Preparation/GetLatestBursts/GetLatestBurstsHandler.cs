using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestBursts
{
    public class GetLatestBurstsHandler(IPreparationService preparationService,
        ILogger<GetLatestBurstsHandler> logger,
        IHelperService helperService) : IRequestHandler<GetLatestBurstsQuery, Result>
    {
        public async Task<Result> Handle(GetLatestBurstsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetLatestBurstsResult> result = await preparationService.GetLatestBurstsAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
