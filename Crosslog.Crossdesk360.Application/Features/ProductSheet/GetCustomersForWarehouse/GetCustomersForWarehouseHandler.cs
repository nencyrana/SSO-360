using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetCustomersForWarehouse
{
    public class GetCustomersForWarehouseHandler(
    IProductSheetService productSheetService,
    IHelperService helperService,
    ILogger<GetCustomersForWarehouseHandler> logger)
    : IRequestHandler<GetCustomersForWarehouseQuery, Result>
    {
        public async Task<Result> Handle(GetCustomersForWarehouseQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await productSheetService.GetCustomersForWarehouse(
                    request.WarehouseId,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }

}
