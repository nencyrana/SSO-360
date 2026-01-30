using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelPartialOrder
{
    public class CancelPartialOrderCommand: IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
