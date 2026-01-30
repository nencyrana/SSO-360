using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TransfertPallete.MasterPackIdCibleTextChanged
{
    public class MasterPackIdCibleTextChangedHandler(
     ITransfertPaletteService transfertPaletteService,
     IHelperService helperService,
     ILogger<MasterPackIdCibleTextChangedHandler> logger)
     : IRequestHandler<MasterPackIdCibleTextChangedCommand, Result>
    {
        public async Task<Result> Handle(MasterPackIdCibleTextChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await transfertPaletteService.MasterPackIdCibleTextChangedAsync(
                    request.MasterpackIdSource,
                    request.MasterpackIdCible,
                    cancellationToken);

                return Result.Success();
            }, logger);
        }
    }

}
