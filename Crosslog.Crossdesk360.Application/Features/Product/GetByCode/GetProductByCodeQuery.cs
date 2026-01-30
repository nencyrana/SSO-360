using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetByCode
{
    public class GetProductByCodeQuery : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
