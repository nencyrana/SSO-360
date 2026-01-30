using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderNumber
{
    public class GetOrderNumberQuery:IRequest<Result>
    {
        public string OrderNumberMother { get; set; }
    }
}
