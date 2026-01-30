using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.UpdateProduct
{
    public class UpdateProductHandler(IProductService productService, ILogger<UpdateProductHandler> logger, IHelperService helperService)
       : IRequestHandler<UpdateProductCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productService.UpdateProductAsync(request, true, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
