using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocument
{
    public class DeleteOrderInstructionDocumentCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
        public int OrderDocumentId { get; set; }
    }
}
