using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductBarCodes
{
    public class GetProductBarCodesHandler(IProductService productService,
        ILogger<GetProductBarCodesHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetProductBarCodesQuery, Result>
    {
        public async Task<Result> Handle(GetProductBarCodesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<DropdownResult> lots = await productService.GetProductBarCodesAsync(customerId, query.ProductCode, cancellationToken);
                return Result.Success(lots);
            }, logger);
        }
    }
}
