using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.GetLatestCN23
{
    public class GetLatestCN23Handler(IPreparationService preparationService,
        ILogger<GetLatestCN23Handler> logger,
        IHelperService helperService) : IRequestHandler<GetLatestCN23Query, Result>
    {
        public async Task<Result> Handle(GetLatestCN23Query query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await preparationService.GetLatestCN23Async(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
