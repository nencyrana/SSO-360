using Crosslog.Crossdesk360.Application.Features.Order.GetTvaCodes;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ITaxService
    {
        Task<int> GetCustomerTvaRateIdAsync(int customerId, CancellationToken cancellationToken = default);
        Task<string> GetTvaCodeByIdAsync(int tvaRateId, CancellationToken cancellationToken = default);
        Task<List<GetTvaCodesResult>> GetTvaCodesAsync(GetTvaCodesQuery query, CancellationToken cancellationToken = default);
    }
}
