using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Reception.GetProductCategories;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductCategory
{
    public class UpdateProductCategoryHandler(IProductCategoriesService productCategoriesService, ILogger<UpdateProductCategoryHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductCategoryCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductCategoryCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productCategoriesService.UpdateProductCategoryAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
