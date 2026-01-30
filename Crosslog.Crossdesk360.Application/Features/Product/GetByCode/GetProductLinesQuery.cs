using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetByCode
{
    public class GetProductLinesQuery : IRequest<Result>
    {
        public string ProductAnyCode { get; set; }
    }
}
