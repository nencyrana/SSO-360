using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.CacheManagement.DeleteCache;
using Crosslog.Crossdesk360.Application.Features.CacheManagement.GetCacheExpiry;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CacheManagementService(ICacheService cacheService,
        IMenuService menuService,
        ILocalizationService localizationService,
        IGlobalCustomerService globalCustomerService,
        IApplicationService applicationService,
        IQuickAccessService quickAccessService) : ICacheManagementService
    {
        public async Task<List<GetCacheExpiryResult>> GetCacheAsync(GetCacheExpiryQuery query, CancellationToken token)
        {
            if (query == null || string.IsNullOrEmpty(query.Keys))
            {
                return null;
            }
            var keys = query.Keys.Split(",", StringSplitOptions.RemoveEmptyEntries);
            var tasks = keys.Select(async key =>
            {
                string metaKey = AppConsts.CacheKeys.CacheExpirationKey + key;
                var timestamps = await cacheService.GetOrDefaultAsync<CacheExpiryResult>(metaKey, token);

                return timestamps == null
                    ? null
                    : new GetCacheExpiryResult
                    {
                        Key = key,
                        CreatedAt = timestamps.CreatedAt,
                        ExpiredAt = timestamps.ExpireAt
                    };
            });

            var results = await Task.WhenAll(tasks);
            return results.Where(r => r != null).ToList()!;
        }

        public async Task<bool> DeleteCacheAsync(DeleteCacheCommand command, CancellationToken token)
        {
            if (command == null || string.IsNullOrEmpty(command.Key))
            {
                return false;
            }
            await cacheService.RemoveAsync(command.Key, token);
            return true;
        }
        public async Task<Result> RefreshCacheAsync(string key, CancellationToken ctx)
        {
            if (string.IsNullOrEmpty(key)) return Result.Failure(ClientErrors.InvalidCacheKey);
            object data = key switch
            {
                AppConsts.CacheKeys.Localizations => await localizationService.GetLocalizationAsync(ctx),
                AppConsts.CacheKeys.Menus => await menuService.GetAllMenusAsync(ctx),
                AppConsts.CacheKeys.Applications => await applicationService.GetApplicationAsync(ctx),
                AppConsts.CacheKeys.Languages => await localizationService.GetLanguageAsync(ctx),
                AppConsts.CacheKeys.Countries => await quickAccessService.GetCountriesAsync(ctx),
                AppConsts.CacheKeys.Menus + "_Dev" => await menuService.GetAllMenusAsync(ctx),
                AppConsts.CacheKeys.Customers => await globalCustomerService.GetCustomersAsync(ctx),
                _ => null
            };

            if (data == null)
                return Result.Failure(ClientErrors.InvalidCacheKey);

            await cacheService.SetAsync(key, data, ctx);
            return Result.Success($"{key} cache has been refreshed");
        }
    }
}
