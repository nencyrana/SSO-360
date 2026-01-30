using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCacheVersion
{
    public class RefreshCacheVersionHandler(IQuickAccessService quickAccessService,IHelperService helperService,
        ILogger<RefreshCacheVersionHandler> logger) : IRequestHandler<RefreshCacheVersionCommand, Result>
    {
        public async Task<Result> Handle(RefreshCacheVersionCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await quickAccessService.RefreshCacheVersionAsync(command.Key, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
