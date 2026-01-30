using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductLocationTypes
{
    public class GetProductLocationTypesHandler(IProductCategoriesService productCategoriesService, ILogger<GetProductLocationTypesHandler> logger, IHelperService helperService) : IRequestHandler<GetProductLocationTypesQuery, Result>
    {
        public async Task<Result> Handle(GetProductLocationTypesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StandardListResult> result = await productCategoriesService.GetProductLocationTypesAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
