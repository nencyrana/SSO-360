using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderToSendAsPartial
{
    public class SetOrderToSendAsPartialCommand: IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
