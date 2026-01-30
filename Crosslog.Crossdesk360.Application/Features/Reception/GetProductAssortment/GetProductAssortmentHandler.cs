using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortment
{
    public class GetProductAssortmentHandler(IProductCategoriesService productCategoriesService, ILogger<GetProductAssortmentHandler> logger, IHelperService helperService) : IRequestHandler<GetProductAssortmentQuery, Result>
    {
        public async Task<Result> Handle(GetProductAssortmentQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ProductAssortment> result = await productCategoriesService.GetProductAssortmentAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
