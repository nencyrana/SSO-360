using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange
{
    internal class HandleBoxNumberChangeHandler(
     IControlePeseeService controlePeseeService,
     IHelperService helperService,
     ILogger<HandleBoxNumberChangeHandler> logger)
     : IRequestHandler<HandleBoxNumberChangeCommand, Result>
    {
        public async Task<Result> Handle(HandleBoxNumberChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleBoxNumberChangeResult result = await controlePeseeService.HandleBoxNumberChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
