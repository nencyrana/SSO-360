using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetVerificationGroupForProduct
{
    public class GetVerificationGroupForProductHandler(IProductSheetService productSheetService, IHelperService helperService,
    ILogger<GetVerificationGroupForProductHandler> logger) : IRequestHandler<GetVerificationGroupForProductQuery, Result>
    {
        public async Task<Result> Handle(GetVerificationGroupForProductQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.GetVerificationGroupForProductAsync(
                    request.ProductCode,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }
}
