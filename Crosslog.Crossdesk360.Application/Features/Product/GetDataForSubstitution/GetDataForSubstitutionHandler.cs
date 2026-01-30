using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution
{
    public class GetDataForSubstitutionHandler(IProductService productService,
        ILogger<GetDataForSubstitutionHandler> logger,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetDataForSubstitutionQuery, Result>
    {
        public async Task<Result> Handle(GetDataForSubstitutionQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                GetDataForSubstitutionResult substitution = await productService.GetDataForSubstitutionAsync(customerId, query.ProductCode, cancellationToken);
                return Result.Success(substitution);
            }, logger);
        }
    }
}
