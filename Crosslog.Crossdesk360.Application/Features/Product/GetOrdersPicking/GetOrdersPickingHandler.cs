using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetOrdersPicking
{
    public class GetOrdersPickingHandler(IProductService productService,
        ILogger<GetOrdersPickingHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetOrdersPickingQuery, Result>
    {
        public async Task<Result> Handle(GetOrdersPickingQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<DropdownResult> result = await productService.GetOrdersPickingAsync(customerId, query, cancellationToken);
                return Result.Success(result);

            }, logger);
        }
    }
}
