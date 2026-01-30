using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetByCode
{
    public class GetProductByCodeHandler(IProductService productService,
        IMessageService messageService,
        ILogger<GetProductByCodeHandler> logger,
        IHelperService helperService) : IRequestHandler<GetProductByCodeQuery, Result>
    {
        public async Task<Result> Handle(GetProductByCodeQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                OrderLineResult? product = await productService.GetProductByCodeAsync(query.ProductCode, cancellationToken);
                if (product != null) return Result.Success(product);

                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NoProductFound, cancellationToken));
            }, logger);
        }
    }
}
