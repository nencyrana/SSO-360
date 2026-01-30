using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IBrandService
    {
        Task<List<GetBrandListResult>> GetBrandListCacheAsync(CancellationToken cancellationToken);
        Task<int?> GetBrandIdByCodeAsync(int customerId, string brandCode, CancellationToken cancellationToken);
        Task<Brand?> GetBrandByCodeAsync(int customerId, string code, CancellationToken cancellationToken);
        Task<bool> BrandExistAsync(int customerId, string brandCode, int languageId, CancellationToken cancellationToken = default);
        Task<bool> IsBrandAuthorizedAsync(int customerId, string brandCode, int authenticationUserId, CancellationToken cancellationToken = default);
        Task<BrandResult?> GetBrandByParameterAsync(string parameterName, string parameterValue, int customerId, int brandIdSource, CancellationToken cancellationToken = default);
    }
}
