using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPackProductDetail
{
    public class GetPackProductDetailQuery: IRequest<Result>
    {
        public string PackNumber { get; set; }
    }
}
