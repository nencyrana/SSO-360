using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
namespace Crosslog.Crossdesk360.Application.Features.Order.ValidateProductLots
{
    public class ValidateProductLotsCommand : IRequest<Result>
    {
        public List<ProductLotResult> ProductLotList { get; set; }
        public int Quantity { get; set; }
        public int OrderLineId { get; set; }
    }
}
