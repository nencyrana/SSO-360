using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleProductTextChange
{
    public class HandleProductTextChangeHandler(
      IProductSheetService productSheetService,
      IHelperService helperService,
      ILogger<HandleProductTextChangeHandler> logger)
      : IRequestHandler<HandleProductTextChangeQuery, Result>
    {
        public async Task<Result> Handle(HandleProductTextChangeQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var product = await productSheetService.handleProductTextChangeAsync(request.ProductCode,request.Historique, cancellationToken);
                return Result.Success(product);
            }, logger);
        }
    }

}
