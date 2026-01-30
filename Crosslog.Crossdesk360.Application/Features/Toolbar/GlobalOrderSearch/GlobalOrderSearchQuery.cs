using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Toolbar.GlobalOrderSearch
{
    public class GlobalOrderSearchQuery : IRequest<Result>
    {
        public OrderSearchBy OrderSearchBy { get; set; }
        public string Number { get; set; }
    }

    public enum OrderSearchBy
    {
        TrackingNumber,
        OrderNumber
    }
}
