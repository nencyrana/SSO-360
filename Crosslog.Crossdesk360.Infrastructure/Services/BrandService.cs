using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Text;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class BrandService(IUserContext userContext,
        IGlobalCustomerRepository repository,
        ICacheService cacheService) : IBrandService
    {
        public async Task<List<GetBrandListResult>> GetBrandListCacheAsync(CancellationToken cancellationToken)
        {
            int customerId = userContext.CustomerId;
            string key = $"{AppConsts.CacheKeys.BrandLists}_{customerId}";
            List<GetBrandListResult>? brandList = await cacheService
                .GetOrSetAsync<List<GetBrandListResult>>(key,
                async token => await GetBrandListAsync(customerId, token), token: cancellationToken) ?? [];
            await cacheService.UpdateVersionAsync(key, cancellationToken);
            return brandList;
        }

        public async Task<Brand?> GetBrandByCodeAsync(int customerId, string code, CancellationToken cancellationToken)
            => await repository.GetQuery<Brand>()
                    .FirstOrDefaultAsync(b => b.CustomerId == customerId && b.Code == code, cancellationToken);

        public async Task<int?> GetBrandIdByCodeAsync(int customerId, string brandCode, CancellationToken cancellationToken)
            => (await GetBrandListCacheAsync(cancellationToken)).Find(x => x.Code == brandCode)?.BrandId;

        public async Task<bool> IsBrandAuthorizedAsync(int customerId, string brandCode, int authenticationUserId, CancellationToken cancellationToken = default)
            => await repository
                   .GetQuery<AuthenticationUserBrand>()
                   .AnyAsync(
                       x => x.AuthenticationUserId == authenticationUserId &&
                            x.Brand.CustomerId == customerId &&
                            x.Brand.Code == brandCode,
                       cancellationToken
                   );

        public async Task<bool> BrandExistAsync(int customerId, string brandCode, int languageId, CancellationToken cancellationToken = default)
        {
            return await repository.GetQuery<Brand>()
                .AnyAsync(b =>
                    b.CustomerId == customerId &&
                    b.Code == brandCode &&
                    (b.LanguageId == null || b.LanguageId == languageId), cancellationToken);
        }

        public async Task<BrandResult?> GetBrandByParameterAsync(string parameterName, string parameterValue, int customerId, int brandIdSource, CancellationToken cancellationToken = default)
        {
            string query = string.Format(null, CompositeFormat.Parse(OrderQueries.SQL_BRAND_CODE_PARAMETER_GET),
                                         SqlQueryTools.EscapeString(parameterName),
                                         SqlQueryTools.EscapeString(parameterValue),
                                         customerId,
                                         brandIdSource);

            BrandResult? result = await repository.GetSqlQuery<BrandResult>(query,
                             new MySqlParameter("CustomerId", customerId),
                             new MySqlParameter("BrandIdSource", brandIdSource)).FirstOrDefaultAsync(cancellationToken);

            return result;
        }

        private async Task<List<GetBrandListResult>> GetBrandListAsync(int customerId, CancellationToken cancellationToken)
        {
            return await repository.GetQuery<Brand>()
                .Where(b => b.Active == 1 && b.CustomerId == customerId)
                .Select(b => new GetBrandListResult
                {
                    Code = b.Code,
                    Label = b.Label,
                    BrandId = b.BrandId
                })
                .ToListAsync(cancellationToken);
        }
    }
}
