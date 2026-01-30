using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.UpdateProductLot
{
    public class UpdateProductLotHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<UpdateProductLotHandler> logger)
    : IRequestHandler<UpdateProductLotCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductLotCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.UpdateProductLotAsync(
                    request.ProductLotId,
                    request.ProductLotCode,
                    request.ProductLotDate,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }
}
