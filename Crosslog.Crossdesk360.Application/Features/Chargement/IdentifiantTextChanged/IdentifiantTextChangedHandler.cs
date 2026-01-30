using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.IdentifiantTextChanged
{
    public class IdentifiantTextChangedHandler(
      IRepartitionService repartitionService,
      IHelperService helperService,
      ILogger<IdentifiantTextChangedHandler> logger)
      : IRequestHandler<IdentifiantTextChangedCommand, Result>
    {
        public async Task<Result> Handle(IdentifiantTextChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var value = await repartitionService.UpdateTruckAsync(request.WarehouseId, int.Parse(request.IdentifiantText), request.TruckText, cancellationToken);
                return Result.Success(value);
            }, logger);
        }
    }
}
