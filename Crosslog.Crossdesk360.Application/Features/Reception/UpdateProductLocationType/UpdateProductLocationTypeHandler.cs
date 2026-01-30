using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductLocationType
{
    public class UpdateProductLocationTypeHandler(IProductCategoriesService productCategoriesService, ILogger<UpdateProductLocationTypeHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductLocationTypeCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductLocationTypeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productCategoriesService.UpdateProductLocationTypesAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
