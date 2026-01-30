using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductLots
{
    public class GetProductLotsQuery : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
