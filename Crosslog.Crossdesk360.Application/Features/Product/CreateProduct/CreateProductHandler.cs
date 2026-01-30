using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.CreateProduct
{
    public class CreateProductHandler(IProductService productService,
        IUserContext userContext,
        ILogger<CreateProductHandler> logger,
        IHelperService helperService) : IRequestHandler<CreateProductCommand, Result>
    {
        public async Task<Result> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                await productService.CreateProductAsync(customerId, command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
