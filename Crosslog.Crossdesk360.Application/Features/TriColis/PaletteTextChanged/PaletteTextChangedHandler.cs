using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.PaletteTextChanged
{
    public class PaletteTextChangedHandler(
     ITriColisService triColisService,
     IHelperService helperService,
     ILogger<PaletteTextChangedHandler> logger)
     : IRequestHandler<PaletteTextChangedCommand, Result>
    {
        public async Task<Result> Handle(PaletteTextChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await triColisService.PaletteTextChangedAsync(
                    request.PaletteText,
                    request.ColisText,
                    request.ZoneParam,
                    request.ZoneText,
                    request.CarrierText,
                    request.PickPointNumber,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }
}
