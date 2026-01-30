using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetAvailableProductLots
{
    public class GetAvailableProductLotsQuery : IRequest<Result>
    {
        public int OrderLineId { get; set; }
        public int ProductId { get; set; }
    }
}
