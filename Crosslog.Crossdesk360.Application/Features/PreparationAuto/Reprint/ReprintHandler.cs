using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PreparationAuto.Reprint
{
    public class ReprintHandler(IHelperService helperService,
        IPreparationAutoService preparationAutoService,
        ILogger<ReprintHandler> logger) : IRequestHandler<ReprintCommand, Result>
    {
        public async Task<Result> Handle(ReprintCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await preparationAutoService.ReprintAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
