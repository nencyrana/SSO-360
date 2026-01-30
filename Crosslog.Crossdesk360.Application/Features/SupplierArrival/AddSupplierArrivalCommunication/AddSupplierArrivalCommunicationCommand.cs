using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddSupplierArrivalCommunication
{
    public class AddSupplierArrivalCommunicationCommand: IRequest<Result>
    {
        public int ArrivalId { get; set; }
        public string Comment { get; set; }
        public int IsCrossLog { get; set; }
        public bool IsReply { get; set; }
    }
}
