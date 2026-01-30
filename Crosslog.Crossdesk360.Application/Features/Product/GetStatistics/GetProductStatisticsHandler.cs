using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStatistics
{
    public class GetProductStatisticsHandler(IProductService productService,
        ILogger<GetProductStatisticsHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetProductStatisticsQuery, Result>
    {
        public async Task<Result> Handle(GetProductStatisticsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<GetProductStatisticsResult> statistics = await productService.GetStatisticsAsync(customerId, query.ProductCode, cancellationToken);
                return Result.Success(statistics);
            }, logger);
        }
    }
}
