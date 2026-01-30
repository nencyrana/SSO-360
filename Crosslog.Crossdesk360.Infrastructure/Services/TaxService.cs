using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetTvaCodes;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class TaxService(IGlobalCustomerRepository repository) : ITaxService
    {
        public async Task<int> GetCustomerTvaRateIdAsync(int customerId, CancellationToken cancellationToken = default)
         => await repository
                .GetQuery<Customer>()
                .Where(c => c.CustomerId == customerId)
                .Select(c => (int?)c.TaxRateId)
                .FirstOrDefaultAsync(cancellationToken) ?? 0;

        public async Task<string> GetTvaCodeByIdAsync(int tvaRateId, CancellationToken cancellationToken = default)
        => await repository
                .GetQuery<TaxRate>()
                .Where(t => t.TaxRateId == tvaRateId)
                .Select(t => t.Code)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        public async Task<List<GetTvaCodesResult>> GetTvaCodesAsync(GetTvaCodesQuery query, CancellationToken cancellationToken = default)
          => await repository.GetQuery<TaxRate>()
                 .Where(tr => tr.ShowOrder > 0)
                 .OrderBy(tr => tr.ShowOrder)
                 .Select(tr => new GetTvaCodesResult
                 {
                     Id = tr.Code.ToString(),
                     Label = tr.DefaultRate.ToString(CultureInfo.InvariantCulture)
                 })
                 .ToListAsync(cancellationToken: cancellationToken);
    }
}
