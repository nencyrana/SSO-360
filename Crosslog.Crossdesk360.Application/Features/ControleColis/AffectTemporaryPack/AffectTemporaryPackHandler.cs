using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.AffectTemporaryPack
{
    public class AffectTemporaryPackHandler(
     IControleColisService controleColisService,
     IHelperService helperService,
     ILogger<AffectTemporaryPackHandler> logger)
     : IRequestHandler<AffectTemporaryPackCommand, Result>
    {
        public async Task<Result> Handle(AffectTemporaryPackCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                AffectTemporaryPackResult result = await controleColisService.AffectTemporaryPackAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
