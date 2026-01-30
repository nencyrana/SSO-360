using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrderLinesPartial
{
    public class GetOrderLinesPartialQuery : IRequest<Result>
    {
        public string OrderNumber {  get; set; }
    }
}
