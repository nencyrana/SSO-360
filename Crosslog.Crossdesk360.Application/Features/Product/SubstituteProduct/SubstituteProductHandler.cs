using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.SubstituteProduct
{
    public class SubstituteProductHandler(IProductService productService,
        ILogger<SubstituteProductHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<SubstituteProductCommand, Result>
    {
        public async Task<Result> Handle(SubstituteProductCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;

                Result result = await productService.SubstituteProductAsync(customerId, command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
