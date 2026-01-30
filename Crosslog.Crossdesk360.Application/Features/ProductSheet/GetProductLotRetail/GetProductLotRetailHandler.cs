using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductLotRetail
{
    public class GetProductLotRetailHandler(
     IProductSheetService productSheetService,
     IHelperService helperService,
     ILogger<GetProductLotRetailHandler> logger)
     : IRequestHandler<GetProductLotRetailQuery, Result>
    {
        public async Task<Result> Handle(GetProductLotRetailQuery request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.GetProductLotRetailAsync(request.ProductLotId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
