using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.AddQuantiteRebus
{
    public class AddQuantiteRebusHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<AddQuantiteRebusHandler> logger)
    : IRequestHandler<AddQuantiteRebusCommand, Result>
    {
        public async Task<Result> Handle(AddQuantiteRebusCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int updatedQuantity = await productSheetService.AddQuantiteRebusAsync(
                    request.ProductCode,
                    request.Location,
                    request.Quantity,
                    cancellationToken);

                return Result.Success(updatedQuantity);
            }, logger);
        }
    }

}
