using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductStockRatio
{
    public class UpdateProductStockRatioHandler(IProductCategoriesService productCategoriesService, ILogger<UpdateProductStockRatioHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductStockRatioCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductStockRatioCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productCategoriesService.UpdateProductStockRatioAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
