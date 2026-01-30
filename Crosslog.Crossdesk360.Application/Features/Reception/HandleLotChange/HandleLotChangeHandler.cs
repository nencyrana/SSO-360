using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange
{
    public class HandleLotChangeHandler(IReceptionService receptionService, ILogger<HandleLotChangeHandler> logger, IHelperService helperService) : IRequestHandler<HandleLotChangeCommand, Result>
    {
        public async Task<Result> Handle(HandleLotChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleLotChangeResult result = await receptionService.HandleLotChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
