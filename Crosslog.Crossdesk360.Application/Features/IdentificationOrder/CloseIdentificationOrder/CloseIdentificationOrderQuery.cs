using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseIdentificationOrder
{
    public class CloseIdentificationOrderQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string DeliveryNote { get; set; }
        public int DeliveryOrderState { get; set; }
    }
}
