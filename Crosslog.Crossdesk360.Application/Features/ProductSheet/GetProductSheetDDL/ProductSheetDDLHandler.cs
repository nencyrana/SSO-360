using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductSheetDDL
{
    public class ProductSheetDDLHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<ProductSheetDDLHandler> logger)
    : IRequestHandler<ProductSheetDDLQuery, Result>
    {
        public async Task<Result> Handle(ProductSheetDDLQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.ProductSheetDDLAsync( cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }

}
