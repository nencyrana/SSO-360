using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.CloseBurst
{
    public class CloseBurstHandler(IHelperService helperService,
        IPrelevementService prelevementService,
        ILogger<CloseBurstHandler> logger) : IRequestHandler<CloseBurstCommand, Result>
    {
        public async Task<Result> Handle(CloseBurstCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await prelevementService.CloseBurstAsync(command.BurstId, false, null, cancellationToken);
            }, logger);
        }
    }
}
