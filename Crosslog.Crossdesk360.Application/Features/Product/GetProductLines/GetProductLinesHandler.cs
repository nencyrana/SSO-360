using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Product.GetByCode;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductLines
{
    public class GetProductLinesHandler(IProductService productService,
        ILogger<GetProductLinesHandler> logger, IHelperService helperService) : IRequestHandler<GetProductLinesQuery, Result>
    {
        public async Task<Result> Handle(GetProductLinesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ProductLineResult> productLines = await productService.GetProductLinesAsync(query.ProductAnyCode, cancellationToken);
                return Result.Success(productLines);
            }, logger);
        }
    }
}
