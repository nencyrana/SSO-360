using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.RemoveQuantiteRebus
{
    public class RemoveQuantiteRebusHandler(IProductSheetService productSheetService,
    IHelperService helperService, ILogger<RemoveQuantiteRebusCommand> logger) : IRequestHandler<RemoveQuantiteRebusCommand, Result>
    {
        public async Task<Result> Handle(RemoveQuantiteRebusCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int updatedQuantity = await productSheetService.RemoveQuantiteRebusAsync(
                    request.ProductCode,
                    request.Location,
                    request.Quantity,
                    cancellationToken);

                return Result.Success(updatedQuantity);
            }, logger);
        }
    }
}
