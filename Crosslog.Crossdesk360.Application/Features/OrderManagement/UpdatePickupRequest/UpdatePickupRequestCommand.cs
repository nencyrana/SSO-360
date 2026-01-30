using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UpdatePickupRequest
{
    public class UpdatePickupRequestCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
        public int? OrderGroupingId { get; set; }
        public int PickingRequest { get; set; }
        public DocumentInstructionManagementType DocumentManagementType { get; set; }
    }
}
