using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class ChargementService(IGlobalCustomerRepository repository,IRepartitionService repartitionService, 
        IToolsService toolsService) : IChargmentService
    {
       public async Task<List<StandardListResult>> WarehouseIndexChangedAsync(int warehouseId, CancellationToken cancellationToken = default)
       {
            List<int> customerIds = await toolsService.GetCustomersIdOfWarehouseAsync(warehouseId, false, null, cancellationToken);
            return await GetCarrierListDBAsync(customerIds, cancellationToken);
       }
       private async Task<List<StandardListResult>> GetCarrierListDBAsync(List<int> customerIds, CancellationToken cancellationToken = default)
       {
            var query = from carrier in repository.GetQuery<Carrier>()
                        join parameters in repository.GetQuery<CarrierParameter>()
                            on carrier.CarrierId equals parameters.CarrierId
                        where carrier.CarrierPlateformId != null
                        select new { carrier.CollectName, parameters.CustomerId };

            if (customerIds != null && customerIds.Count > 0)
                query = query.Where(x => customerIds.Contains(x.CustomerId));

            var result = await query
                .GroupBy(x => x.CollectName)
                .Select(g => new StandardListResult
                {
                    Id = g.Key,
                    Label = g.Key
                })
                .ToListAsync(cancellationToken);

            return result;
       }

    }
}
