using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry
{
    public class GetCacheExpiryHandler(IHelperService helperService,
        ICacheManagementService cacheManagementService, 
        ILogger<GetCacheExpiryHandler> logger) : IRequestHandler<GetCacheExpiryQuery, Result>
    {
        public async Task<Result> Handle(GetCacheExpiryQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetCacheExpiryResult> data = await cacheManagementService.GetCacheAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
