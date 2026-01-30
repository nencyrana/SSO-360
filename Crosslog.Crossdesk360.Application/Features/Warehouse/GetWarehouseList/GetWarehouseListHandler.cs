using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouseList
{
    public class GetWarehouseListHandler(IHelperService helperService,
        IQuickAccessService quickAccessService,
        ILogger<GetWarehouseListHandler> logger) : IRequestHandler<GetWarehouseListQuery, Result>
    {
        public async Task<Result> Handle(GetWarehouseListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<WarehouseListResult> result = await quickAccessService.GetAllWarehouseListAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
