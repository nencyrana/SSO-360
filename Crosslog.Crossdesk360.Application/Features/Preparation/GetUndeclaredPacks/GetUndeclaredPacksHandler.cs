using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetUndeclaredPacks
{
    public class GetUndeclaredPacksHandler(IPreparationService preparationService,
        ILogger<GetUndeclaredPacksHandler> logger,
        IHelperService helperService) : IRequestHandler<GetUndeclaredPacksQuery, Result>
    {
        public async Task<Result> Handle(GetUndeclaredPacksQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ItemListResult> result = await preparationService.GetUndeclaredPacksAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
