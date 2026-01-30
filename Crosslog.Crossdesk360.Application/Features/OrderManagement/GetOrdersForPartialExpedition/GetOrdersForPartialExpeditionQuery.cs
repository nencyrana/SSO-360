using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForPartialExpedition
{
    public class GetOrdersForPartialExpeditionQuery : IRequest<Result>
    {
        public string? OrderNumber { get; set; }
    }
}
