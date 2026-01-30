using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HandleQuantityChange
{
    public class HandleQuantityChangeHandler(IReceptionService receptionService, ILogger<HandleQuantityChangeHandler> logger, IHelperService helperService) : IRequestHandler<HandleQuantityChangeCommand, Result>
    {
        public async Task<Result> Handle(HandleQuantityChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleQuantityChangeResult result = await receptionService.HandleQuantityChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
