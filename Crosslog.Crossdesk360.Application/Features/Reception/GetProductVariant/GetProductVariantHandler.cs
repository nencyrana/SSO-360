using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductVariant
{
    public class GetProductVariantHandler(IProductCategoriesService productCategoriesService, ILogger<GetProductVariantHandler> logger, IHelperService helperService) : IRequestHandler<GetProductVariantQuery, Result>
    {
        public async Task<Result> Handle(GetProductVariantQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ProductVariantResult> result = await productCategoriesService.GetProductVariantAsync(query.ProductCode, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
