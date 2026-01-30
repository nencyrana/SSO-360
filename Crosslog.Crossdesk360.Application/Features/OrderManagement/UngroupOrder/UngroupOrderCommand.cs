using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UngroupOrder
{
    public class UngroupOrderCommand: IRequest<Result>
    {
        public int OrderId { get; set; }
    }
}
