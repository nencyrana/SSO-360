using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.ValidateProductVerification
{
    public class ValidateProductVerificationHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<ValidateProductVerificationHandler> logger)
    : IRequestHandler<ValidateProductVerificationCommand, Result>
    {
        public async Task<Result> Handle(ValidateProductVerificationCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.ValidateProductVerification(
                    request.StockVerificationResult,
                    request.ProductCodeText,
                    request.LocationText,
                    request.QuantityVariant,
                    request.ProductVariantId,
                    request.QuantityText,
                    request.LotText,
                    request.DateText,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }

}
