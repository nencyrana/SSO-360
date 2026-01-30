using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductList
{
    public class GetProductListHandler(IProductService productService, ILogger<GetProductListHandler> logger, IHelperService helperService) : IRequestHandler<GetProductListQuery, Result>
    {
        public async Task<Result> Handle(GetProductListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ProductSearchEFQueryResult> productLines = await productService.GetProductListAsync(query, cancellationToken);
                return Result.Success(productLines);
            }, logger);
        }
    }
}
