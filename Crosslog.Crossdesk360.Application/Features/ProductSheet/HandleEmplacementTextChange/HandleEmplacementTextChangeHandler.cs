using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementTextChange
{
    public class HandleEmplacementTextChangeHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<HandleEmplacementTextChangeHandler> logger)
    : IRequestHandler<HandleEmplacementTextChangeQuery, Result>
    {
        public async Task<Result> Handle(HandleEmplacementTextChangeQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.HandleEmplacementTextChangeAsync(
                    request.LocationText,
                    request.ProductCode,
                    cancellationToken
                );
                return Result.Success(result);
            }, logger);
        }
    }

}
