using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.UpdateProductForProductSheet
{
    public class UpdateProductForProductSheetHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<UpdateProductForProductSheetHandler> logger)
    : IRequestHandler<UpdateProductForProductSheetCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductForProductSheetCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productSheetService.UpdateProductForProductSheet(request, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }

}
