#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Parcel.Finish;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class AuthService(ICacheService cacheService,
        IConfiguration configuration,
        IFinishParcelingService finishParcelingService) : IAuthService
    {
        public async Task<string> GetWarehouseAuthTokenAsync(CancellationToken ctx = default)
        {
            string key = AppConsts.CacheKeys.LoginToken;
            string? token = await cacheService.GetOrSetAsync(AppConsts.CacheKeys.LoginToken,
                        async ctx => await GetAuthTokenAsync(), TimeSpan.FromMinutes(30), token: ctx);

            await cacheService.UpdateVersionAsync(key, ctx);
            return token ?? string.Empty;
        }

        private async Task<string> GetAuthTokenAsync()
        {
            LoginRequest loginRequest = new LoginRequest
            {
                username = configuration["LoginRequest:Username"]!,
                password = configuration["LoginRequest:Password"]!
            };

            Refit.ApiResponse<string> response = await finishParcelingService.AuthenticateAsync(loginRequest, string.Empty);

            string? token = JsonSerializer.Deserialize<string>(response.Content!);
            return token ?? string.Empty;
        }
    }
}
