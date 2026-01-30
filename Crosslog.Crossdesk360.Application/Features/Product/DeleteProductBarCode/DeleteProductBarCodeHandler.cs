using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.DeleteProductBarCode
{
    public class DeleteProductBarCodeHandler(IProductService productService,
        ILogger<DeleteProductBarCodeHandler> logger,
        IHelperService helperService) : IRequestHandler<DeleteProductBarCodeCommand, Result>
    {
        public async Task<Result> Handle(DeleteProductBarCodeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productService.DeleteProductBarCodeAsync(command.ProductBarCodeId, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
