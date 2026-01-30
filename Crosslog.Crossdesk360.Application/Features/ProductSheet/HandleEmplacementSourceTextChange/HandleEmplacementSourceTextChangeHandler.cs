using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.HandleEmplacementSourceTextChange
{
    public class HandleEmplacementSourceTextChangeHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<HandleEmplacementSourceTextChangeHandler> logger)
    : IRequestHandler<HandleEmplacementSourceTextChangeCommand, Result>
    {
        public async Task<Result> Handle(HandleEmplacementSourceTextChangeCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleEmplacementSourceTextChangeResponse result = await productSheetService.HandleEmplacementSourceTextChangeAsync(
                    request.LocationText,
                    request.ProductCode,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }

}
