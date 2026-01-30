using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleValidateClick
{
    public class HandleValidateClickHandler(
     IControlePeseeService controlePeseeService,
     IHelperService helperService,
     ILogger<HandleValidateClickHandler> logger)
     : IRequestHandler<HandleValidateClickCommand, Result>
    {
        public async Task<Result> Handle(HandleValidateClickCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                HandleValidateClickResult result = await controlePeseeService.HandleValidateClickAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
