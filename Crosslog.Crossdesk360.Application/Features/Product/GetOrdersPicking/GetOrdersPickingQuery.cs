using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetOrdersPicking
{
    public class GetOrdersPickingQuery : IRequest<Result>
    {
        public string BurstId { get; set; }
        public string LocationCode { get; set; }
        public string ProductCode { get; set; }
    }
}
