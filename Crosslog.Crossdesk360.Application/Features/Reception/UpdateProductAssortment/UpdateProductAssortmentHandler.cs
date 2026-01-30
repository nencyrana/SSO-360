using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductAssortment
{
    public class UpdateProductAssortmentHandler(IProductCategoriesService productCategoriesService, ILogger<UpdateProductAssortmentHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductAssortmentCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductAssortmentCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await productCategoriesService.UpdateProductAssortmentAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
