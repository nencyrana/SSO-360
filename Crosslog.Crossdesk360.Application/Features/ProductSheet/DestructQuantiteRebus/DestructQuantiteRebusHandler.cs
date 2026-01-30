using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.DestructQuantiteRebus
{
    public class DestructQuantiteRebusHandler(
     IProductSheetService productSheetService,
     IHelperService helperService,
     ILogger<DestructQuantiteRebusHandler> logger)
     : IRequestHandler<DestructQuantiteRebusCommand, Result>
    {
        public async Task<Result> Handle(DestructQuantiteRebusCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productSheetService.DestructQuantiteRebusAsync(
                    request.ProductCode,
                    request.Location,
                    request.Quantity,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
