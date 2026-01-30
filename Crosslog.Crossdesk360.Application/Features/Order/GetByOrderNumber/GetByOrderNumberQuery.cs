using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetByOrderNumber
{
    public class GetByOrderNumberQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
