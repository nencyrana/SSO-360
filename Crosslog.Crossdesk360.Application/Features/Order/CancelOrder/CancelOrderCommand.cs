using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.CancelOrder
{
    public class CancelOrderCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
