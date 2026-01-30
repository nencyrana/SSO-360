using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Warehouse.GetWarehouse;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class WarehouseService(IGlobalCustomerRepository repository) : IWarehouseService
    {
        public async Task<List<WarehouseResult>> GetWarehouseAsync(CancellationToken cancellationToken = default)
        {
            var result = await repository
                .GetQuery<Domain.Models.Warehouse>()
                .Where(x => x.WarehouseId == 52)
                .Select(x => new WarehouseResult
                {
                    Id = x.WarehouseId,
                    Name = x.Name
                }).ToListAsync(cancellationToken);

            return result;
        }

    }
}
