using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.DeleteProductVariant
{
    public class DeleteProductVariantHandler(IProductService productService, IMessageService messageService, ILogger<DeleteProductVariantHandler> logger, IHelperService helperService) : IRequestHandler<DeleteProductVariantQuery, Result>
    {
        public async Task<Result> Handle(DeleteProductVariantQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await productService.DeleteProductVariantAsync(request, cancellationToken);
                return result ? Result.Success(result) : Result.Failure(await messageService.GetErrorMessage(ClientErrors.ProductVariantNotFound));
            }, logger);
        }
    }
}
