using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddProductBarCodes
{
    public class AddProductBarCodesHandler(IProductService productService,
        ILogger<AddProductBarCodesHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<AddProductBarCodesCommand, Result>
    {
        public async Task<Result> Handle(AddProductBarCodesCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<DropdownResult> barcodes = await productService.AddProductBarCodesAsync(customerId, command, cancellationToken);
                return Result.Success(barcodes);
            }, logger);
        }
    }
}
