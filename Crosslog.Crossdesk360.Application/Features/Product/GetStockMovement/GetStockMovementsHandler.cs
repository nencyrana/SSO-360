using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement
{
    public class GetStockMovementsHandler(IProductService productService,
        ILogger<GetStockMovementsHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetStockMovementsQuery, Result>
    {
        public async Task<Result> Handle(GetStockMovementsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<GetStockMovementResult> stockMovements = await productService.GetStockMovementsAsync(customerId, query.ProductCode, cancellationToken);
                return Result.Success(stockMovements);
            }, logger);
        }
    }
}
