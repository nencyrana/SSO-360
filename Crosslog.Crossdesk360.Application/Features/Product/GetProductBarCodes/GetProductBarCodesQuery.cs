using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductBarCodes
{
    public class GetProductBarCodesQuery : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
