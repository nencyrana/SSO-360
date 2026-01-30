using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.CarrierIndexChanged
{
    public class CarrierIndexChangedHandler(
     IRepartitionService repartitionService,
     IHelperService helperService,
     ILogger<CarrierIndexChangedHandler> logger)
     : IRequestHandler<CarrierIndexChangedCommand, Result>
    {
        public async Task<Result> Handle(CarrierIndexChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var value = await repartitionService.GetMasterPackCountAsync(request.WarehouseId, request.CarrierText, cancellationToken);
                return Result.Success(value);
            }, logger);
        }
    }
}
