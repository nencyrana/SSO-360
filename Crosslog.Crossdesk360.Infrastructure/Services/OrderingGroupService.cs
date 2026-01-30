using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class OrderingGroupService(IGlobalCustomerRepository repository) : IOrderingGroupService
    {
        public async Task UpdateOrderingGroupControlRequiredAsync(int groupNumber, CancellationToken cancellationToken)
        {
            await repository.GetQuery<OrderingGroup>()
                .Where(g => g.GroupNumber == groupNumber)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(g => g.ControlRequired, 1),
                    cancellationToken);
        }

        public async Task<int> CreateOrderingGroupPackAsync(int groupNumber, CancellationToken cancellationToken)
        {
            OrderingGroupPack orderingGroupPack = new OrderingGroupPack
            {
                GroupNumber = groupNumber
            };

            await repository.AddAsync(orderingGroupPack, cancellationToken: cancellationToken);

            return orderingGroupPack.OrderingGroupPackId;
        }
    }
}
