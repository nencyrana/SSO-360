using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.AnonymizeCustomerOrder
{
    public class AnonymizeCustomerOrderCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
