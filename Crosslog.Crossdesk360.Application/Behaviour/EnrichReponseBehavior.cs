using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using System.Diagnostics;

namespace Crosslog.Crossdesk360.Application.Behaviour
{
    public class EnrichReponseBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly Stopwatch _timer;
        private readonly ICacheService _cacheService;

        public EnrichReponseBehavior(ICacheService cacheService)
        {
            _timer = new Stopwatch();
            _cacheService = cacheService;
        }

        public async Task<TResponse> Handle(TRequest request,
                                            RequestHandlerDelegate<TResponse> next,
                                            CancellationToken cancellationToken)
        {
            DateTime startTime = DateTime.UtcNow;
            _timer.Start();

            TResponse? response = await next(); // Call the next handler in the pipeline

            _timer.Stop();

            long elapsedMilliseconds = _timer.ElapsedMilliseconds;

            if (response is Result responseValue)
            {
                var cacheVersions = await _cacheService
                                    .GetOrDefaultAsync<Dictionary<string, string>>(AppConsts.CacheKeys.CacheVersions, token: cancellationToken)
                                    ?? new Dictionary<string, string>();

                HashSet<string> defaultCacheKeys = new HashSet<string>
                                                    {
                                                        AppConsts.CacheKeys.Localizations,
                                                        AppConsts.CacheKeys.Menus,
                                                        AppConsts.CacheKeys.Languages,
                                                        AppConsts.CacheKeys.Applications
                                                    };

                foreach (string key in defaultCacheKeys)
                {
                    if (!cacheVersions.ContainsKey(key))
                    {
                        await _cacheService.UpdateVersionAsync(key, cancellationToken);
                    }
                }

                if (cacheVersions.Count != defaultCacheKeys.Count)
                {
                    cacheVersions = await _cacheService
                                    .GetOrDefaultAsync<Dictionary<string, string>>(AppConsts.CacheKeys.CacheVersions, token: cancellationToken)
                                    ?? new Dictionary<string, string>();
                }

                responseValue.CachingVersions = cacheVersions;

                // Add metadata to the response
                responseValue.MetaData = new MetaData(elapsedMilliseconds, startTime);
            }

            return response;
        }
    }
}
