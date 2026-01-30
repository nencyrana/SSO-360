using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductBillingType
{
    public class UpdateProductBillingTypeHandler(IProductCategoriesService productCategoriesService, ILogger<UpdateProductBillingTypeHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductBillingTypeCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductBillingTypeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productCategoriesService.UpdateProductBillingTypeAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
