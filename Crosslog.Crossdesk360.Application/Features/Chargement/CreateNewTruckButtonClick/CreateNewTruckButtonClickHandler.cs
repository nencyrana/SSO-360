using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.CreateNewTruckButtonClick
{
    public class CreateNewTruckButtonClickHandler(
     IRepartitionService repartitionService,
     IHelperService helperService,
     ILogger<CreateNewTruckButtonClickHandler> logger)
     : IRequestHandler<CreateNewTruckButtonClickCommand, Result>
    {
        public async Task<Result> Handle(CreateNewTruckButtonClickCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await repartitionService.CreateTruckAsync(request.WarehouseId, request.CollectName, request.PrinterName, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
