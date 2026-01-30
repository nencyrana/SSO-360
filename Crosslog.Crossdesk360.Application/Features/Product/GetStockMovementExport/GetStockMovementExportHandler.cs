using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Product.ImportProducts;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport
{
    public class GetStockMovementExportHandler(IProductService productService,
        ILogger<ImportProductsHandler> logger,
        IUserContext userContext,
        IMessageService messageService,
        IHelperService helperService) : IRequestHandler<GetStockMovementExportQuery, Result>
    {
        public async Task<Result> Handle(GetStockMovementExportQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                byte[]? result = await productService.GetStockMovementExportAsync(customerId, query, cancellationToken);
                if (result != null) return Result.Success(result);

                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NoDataFound, cancellationToken));
            }, logger);
        }
    }
}
