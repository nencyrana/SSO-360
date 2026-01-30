using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UnlockBlockingOrderDocumentInstruction
{
    public class UnlockBlockingOrderDocumentInstructionCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
    }
}
