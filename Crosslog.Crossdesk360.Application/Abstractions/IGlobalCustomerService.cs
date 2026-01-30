using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface IGlobalCustomerService
    {
        Task<UserInfoResult> GetCurrentUserAsync(CancellationToken ctx = default);
        Task<string> GetCurrentUserLoginAsync(CancellationToken ctx = default);
        Task<CustomerInfoResult?> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default);
        Task<string> GetParameterValueAsync(int customerId,
                                            string parameterName,
                                            CancellationToken cancellationToken,
                                            string? orderNature = null);
        Task<Dictionary<string, string>> GetParametersValueAsync(int customerId,
                                                                         string parameterNames,
                                                                         CancellationToken cancellationToken,
                                                                         string? orderNature = null);
        Task<List<CustomerInfoResult>> GetCustomersAsync(CancellationToken ctx);
        Task<List<CustomerInfoResult>> GetCustomersCacheAsync(CancellationToken ctx = default);
    }
}
