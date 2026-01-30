using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductBillingTypes
{
    public class GetProductBillingTypesHandler(IProductCategoriesService productCategoriesService, ILogger<GetProductBillingTypesHandler> logger, IHelperService helperService) : IRequestHandler<GetProductBillingTypesQuery, Result>
    {
        public async Task<Result> Handle(GetProductBillingTypesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ItemListResult> result = await productCategoriesService.GetProductBillingTypesAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
