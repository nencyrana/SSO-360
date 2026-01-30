using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.ProductCodeTextChangeProductVerify
{
    public class ProductCodeTextChangeProductVerifyHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<ProductCodeTextChangeProductVerifyHandler> logger)
    : IRequestHandler<ProductCodeTextChangeProductVerifyQuery, Result>
    {
        public async Task<Result> Handle(ProductCodeTextChangeProductVerifyQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var response = await productSheetService.ProductCodeTextChangeProductVerifyAsync(
                    request.ProductCode,
                    cancellationToken);

                return Result.Success(response);
            }, logger);
        }
    }
}
