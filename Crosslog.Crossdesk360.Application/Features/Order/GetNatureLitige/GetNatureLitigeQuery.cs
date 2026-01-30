using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetNatureLitige
{
    public class GetNatureLitigeQuery : IRequest<Result>
    {
        public int? BrandId { get; set; }
    }
}
