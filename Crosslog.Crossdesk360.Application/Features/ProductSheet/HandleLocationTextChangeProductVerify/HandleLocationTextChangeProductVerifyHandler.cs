using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleLocationTextChangeProductVerify
{
    public class HandleLocationTextChangeProductVerifyHandler(
     IProductSheetService productSheetService,
     IHelperService helperService,
     ILogger<HandleLocationTextChangeProductVerifyHandler> logger)
     : IRequestHandler<HandleLocationTextChangeProductVerifyCommand, Result>
    {
        public async Task<Result> Handle(
            HandleLocationTextChangeProductVerifyCommand request,
            CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var response = await productSheetService.HandleLocationTextChangeProductVerifyAsync(
                    request.groupNumber,
                    request.LocationText,
                    request.ProductCodeText,
                    cancellationToken);

                return Result.Success(response);
            }, logger);
        }
    }

}
