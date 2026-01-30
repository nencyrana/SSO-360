using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Get;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse
{
    public class GetWarehouseHandler(ILogger<GetParcelingOrderInformationHandler> logger, IHelperService helperService, IWarehouseService warehouseService) : IRequestHandler<GetWarehouseQuery, Result>
    {
        public async Task<Result> Handle(GetWarehouseQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<WarehouseResult> response = await warehouseService.GetWarehouseAsync(cancellationToken);
                return Result.Success(response);
            }, logger);
        }
    }
}
