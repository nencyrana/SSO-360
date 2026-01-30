using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.UpdateControlPack
{
    public class UpdateControlPackHandler(
     IControleColisService controleColisService,
     IHelperService helperService,
     ILogger<UpdateControlPackHandler> logger)
     : IRequestHandler<UpdateControlPackCommand, Result>
    {
        public async Task<Result> Handle(UpdateControlPackCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await controleColisService.UpdateControlPackAsync(command.ControlPack, command.Global, command.ProductCode ?? string.Empty, command.IsDatabind, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
