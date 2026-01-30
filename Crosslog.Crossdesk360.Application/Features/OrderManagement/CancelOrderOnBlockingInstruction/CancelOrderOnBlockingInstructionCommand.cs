using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction
{
    public class CancelOrderOnBlockingInstructionCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
    }
}
