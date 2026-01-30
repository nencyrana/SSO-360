using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLotTextChangeProductVerify
{
    public class HandleLotTextChangeProductVerifyHandler(
     IProductSheetService productSheetService,
     IHelperService helperService,
     ILogger<HandleLotTextChangeProductVerifyHandler> logger)
     : IRequestHandler<HandleLotTextChangeProductVerifyQuery, Result>
    {
        public async Task<Result> Handle(
            HandleLotTextChangeProductVerifyQuery request,
            CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var response = await productSheetService.HandleLotTextChangeProductVerifyAsync(
                    request.LotText,
                    request.DateLotText,
                    request.ProductCode,
                    cancellationToken);

                return Result.Success(response);
            }, logger);
        }
    }

}
