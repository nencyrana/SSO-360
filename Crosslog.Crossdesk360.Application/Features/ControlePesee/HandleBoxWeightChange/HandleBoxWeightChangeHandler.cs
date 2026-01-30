using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxWeightChange
{
    public class HandleBoxWeightChangeHandler(
     IControlePeseeService controlePeseeService,
     IHelperService helperService,
     ILogger<HandleBoxWeightChangeHandler> logger)
     : IRequestHandler<HandleBoxWeightChangeCommand, Result>
    {
        public async Task<Result> Handle(HandleBoxWeightChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleBoxWeightChangeResult result = await controlePeseeService.HandleBoxWeightChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
