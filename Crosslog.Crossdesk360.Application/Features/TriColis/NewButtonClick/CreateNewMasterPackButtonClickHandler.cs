using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.NewButtonClick
{
    public class CreateNewMasterPackButtonClickHandler(
     ITriColisService triColisService,
     IHelperService helperService,
     ILogger<CreateNewMasterPackButtonClickHandler> logger)
     : IRequestHandler<CreateNewMasterPackButtonClickCommand, Result>
    {
        public async Task<Result> Handle(CreateNewMasterPackButtonClickCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await triColisService.CreateNewMasterPackButtonClickAsync(
                    request.WarehouseId,
                    request.ColisText,
                    request.CarrierText,
                    request.PickPointNumber,
                    request.PrinterName,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }
}
