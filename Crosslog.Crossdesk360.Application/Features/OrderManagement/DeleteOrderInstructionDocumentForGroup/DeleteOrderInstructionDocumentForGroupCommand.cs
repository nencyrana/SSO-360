using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePackInstructionDocument
{
    public class DeleteOrderInstructionDocumentForGroupCommand : IRequest<Result>
    {
        public int OrderGroupingId { get; set; }
        public string DocumentId { get; set; }
    }
}
