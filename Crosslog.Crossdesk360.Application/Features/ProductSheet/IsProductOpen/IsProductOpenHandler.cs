using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.IsProductOpen
{
    public class IsProductOpenHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<IsProductOpenHandler> logger)
    : IRequestHandler<IsProductOpenQuery, Result>
    {
        public async Task<Result> Handle(IsProductOpenQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<StockVerificationResult> result = await productSheetService.IsProductOpenAsync(request.GroupNumber, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
