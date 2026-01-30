using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductLots
{
    public class GetProductLotsHandler(IProductService productService,
        ILogger<GetProductLotsHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetProductLotsQuery, Result>
    {
        public async Task<Result> Handle(GetProductLotsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<GetProductLotCode.GetProductLotsResult> lots = await productService.GetProductLotsAsync(customerId, query.ProductCode, cancellationToken);
                return Result.Success(lots);
            }, logger);
        }
    }
}
