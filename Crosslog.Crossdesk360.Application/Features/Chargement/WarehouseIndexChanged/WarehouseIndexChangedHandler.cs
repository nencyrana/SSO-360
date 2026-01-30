using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.WarehouseIndexChanged
{
    public class WarehouseIndexChangedHandler(
     IChargmentService chargmentService,
     IHelperService helperService,
     ILogger<WarehouseIndexChangedHandler> logger)
     : IRequestHandler<WarehouseIndexChangedQuery, Result>
    {
        public async Task<Result> Handle(WarehouseIndexChangedQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var list = await chargmentService.WarehouseIndexChangedAsync(request.WarehouseId, cancellationToken);
                return Result.Success(list);
            }, logger);
        }
    }
}
