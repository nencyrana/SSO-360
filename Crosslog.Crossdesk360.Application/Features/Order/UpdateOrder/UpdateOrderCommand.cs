using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.UpdateOrder
{
    public class UpdateOrderCommand: CreateOrderCommand, IRequest<Result>
    {
    }
}
