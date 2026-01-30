using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using Mapsy;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ApplicationService(ICacheService cacheService, ICrossAccessRepository repository) : IApplicationService
    {
        public async Task<List<ApplicationResult>?> GetAllAsync(CancellationToken cancellationToken = default)
        {
            string key = AppConsts.CacheKeys.Applications;

            List<ApplicationResult>? applications = await cacheService
                            .GetOrSetAsync<List<ApplicationResult>>(key,
                             async ct => await GetApplicationAsync(ct),
                             token: cancellationToken);

            await cacheService.UpdateVersionAsync(key, cancellationToken);
            return applications;
        }

        public async Task<List<ApplicationResult>> GetApplicationAsync(CancellationToken cancellationToken = default)
        {
            List<Domain.Models.Application> applications = await repository.GetQuery<Domain.Models.Application>()
                                               .AsNoTracking()
                                               .ToListAsync(cancellationToken);

            return applications.AdaptTo<List<ApplicationResult>>();
        }
    }
}
