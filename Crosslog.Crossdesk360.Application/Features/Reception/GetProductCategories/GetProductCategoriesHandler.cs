using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductCategories
{
    public class GetProductCategoriesHandler(IProductCategoriesService productCategoriesService, ILogger<GetProductCategoriesHandler> logger, IHelperService helperService) : IRequestHandler<GetProductCategoriesQuery, Result>
    {
        public async Task<Result> Handle(GetProductCategoriesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await productCategoriesService.GetProductCategoriesAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
