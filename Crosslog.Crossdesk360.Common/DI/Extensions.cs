using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Services;
using Crosslog.Crossdesk360.Common.Shared;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace Crosslog.Crossdesk360.Common.DI
{
    public static class CommonExtensions
    {
        public static void AddCacheService(this IServiceCollection services, RedisOptions? redisOptions)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = new StackExchange.Redis.ConfigurationOptions
                {

                    AbortOnConnectFail = false,
                    EndPoints = { $"{redisOptions.Host}:{redisOptions.Port}" },
                    AllowAdmin = true,
                    //User = user,
                    Password = redisOptions.Password,
                    //Ssl = true, // Enable if your Redis instance requires SSL
                    DefaultDatabase = 0 // Set the default database if required
                };
            });

            services.AddFusionCache()
                .WithDefaultEntryOptions(opt => opt.Duration = TimeSpan.FromMinutes(5))
                .WithDistributedCache(sp => sp.GetRequiredService<IDistributedCache>())
                .WithSerializer(new FusionCacheSystemTextJsonSerializer());


            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IUserContext, UserContextService>();
        }
    }


}
