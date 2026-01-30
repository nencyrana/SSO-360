using Crosslog.Crossdesk360.Application.Features.CacheManagement.DeleteCache;
using Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ICacheManagementService
    {
        Task<List<GetCacheExpiryResult>> GetCacheAsync(GetCacheExpiryQuery query, CancellationToken token);
        Task<bool> DeleteCacheAsync(DeleteCacheCommand command, CancellationToken token); 
        Task<Result> RefreshCacheAsync(string key, CancellationToken cancellationToken);
    }
}
