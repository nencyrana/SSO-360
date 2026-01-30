using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.AddProductBarCodes
{
    public class AddProductBarCodesCommand : IRequest<Result>
    {
        public required string Code { get; set; }
        public required string[] BarCodes { get; set; }
    }
}
