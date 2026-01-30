using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.RefreshCache
{
    public class RefreshCacheHandler(IHelperService helperService,
        ICacheManagementService cacheManagementService,
        ILogger<RefreshCacheHandler> logger) : IRequestHandler<RefreshCacheCommand, Result>
    {
        public async Task<Result> Handle(RefreshCacheCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await cacheManagementService.RefreshCacheAsync(command.Key, cancellationToken);
            }, logger);
        }
    }
}
