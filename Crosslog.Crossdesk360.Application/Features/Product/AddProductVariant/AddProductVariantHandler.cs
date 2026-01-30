

using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddProductVariant
{
    public class AddProductVariantHandler(IProductService productService, ILogger<AddProductVariantHandler> logger, IHelperService helperService) : IRequestHandler<AddProductVariantCommand, Result>
    {
        public async Task<Result> Handle(AddProductVariantCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productService.AddProductVariantAsync(request, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
