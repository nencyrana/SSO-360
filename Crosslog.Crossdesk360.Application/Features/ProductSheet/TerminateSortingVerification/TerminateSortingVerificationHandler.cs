using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.TerminateSortingVerification
{
    public class TerminateSortingVerificationHandler(
       IProductSheetService productSheetService,
       IHelperService helperService,
       ILogger<TerminateSortingVerificationHandler> logger)
       : IRequestHandler<TerminateSortingVerificationCommand, Result>
    {
        public async Task<Result> Handle(TerminateSortingVerificationCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await productSheetService.TerminateSortingVerificationAsync(
                    request.groupNumber,
                    request.Comment,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }
}
