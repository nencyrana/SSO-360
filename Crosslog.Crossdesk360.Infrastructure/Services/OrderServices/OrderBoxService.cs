using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Microsoft.EntityFrameworkCore;

namespace Crosslog.Crossdesk360.Infrastructure.Services.OrderServices
{
    public class OrderBoxService(IGlobalCustomerRepository repository) : IOrderBoxService
    {
        public async Task<string> GetBoxNumberAsync(int customerId, string orderNumber, CancellationToken ctx)
        {
            string? boxNumber = await repository
                .GetQuery<OrderBox>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .OrderByDescending(x => x.OrderBoxId)
                .Select(x => x.BoxNumber)
                .FirstOrDefaultAsync(ctx);

            return boxNumber ?? string.Empty;
        }

        public async Task TryUpdateBoxControlStateAsync(string orderNumber, int customerId, int controlState, CancellationToken ctx = default)
        {
            OrderBox? orderBox = await repository
                .GetQuery<OrderBox>()
                .Where(x => x.CustomerId == customerId && x.OrderNumber == orderNumber)
                .FirstOrDefaultAsync(ctx);

            if (orderBox != null)
            {
                orderBox.ControlState = controlState;
                await repository.UpdateAsync(orderBox, true, ctx);
            }
        }

        public async Task UpdateBoxStateAsync(string orderNumber, int customerId, int state, CancellationToken cancellationToken = default)
           => await repository
                .GetQuery<OrderBox>()
                .Where(ob => ob.OrderNumber == orderNumber && ob.CustomerId == customerId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(ob => ob.State, ob => state),
                    cancellationToken
                );

        public async Task CreateOrderBoxAsync(int customerId, string boxNumber, string orderNumber, CancellationToken ctx = default)
        {
            OrderBox orderbox = new OrderBox
            {
                BoxNumber = boxNumber,
                OrderNumber = orderNumber,
                CustomerId = customerId,
                CreatedDate = DateTime.Now,
                State = 0,
                ControlState = 0
            };

            await repository.AddAsync(orderbox, saveChanges: true, ctx);
        }

        public async Task<bool> IsThisBoxUsedForOtherOrdersAsync(int customerId, string orderNumber, CancellationToken cancellationToken)
        {
            bool result = await repository
                .GetSqlQuery<OrderBox>(OrderQueries.
                    SQL_BOX_USED_FOR_OTHER_ORDERS_GET,
                    new { CustomerId = customerId, OrderNumber = orderNumber }
                )
                .AnyAsync(cancellationToken);

            return result;
        }

        public async Task UpdateBoxControlStateAsync(string orderNumber, int customerId, string boxNumber, int controlState, string login, CancellationToken cancellationToken = default)
           => await repository
                .GetQuery<OrderBox>()
                .Where(ob => ob.OrderNumber == orderNumber && ob.CustomerId == customerId && ob.BoxNumber == boxNumber)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(ob => ob.ControlState, ob => controlState)
                    .SetProperty(ob => ob.ControlTime, ob => DateTime.Now)
                    .SetProperty(ob => ob.ControlLogin, ob => login),
                    cancellationToken
                );
    }
}
