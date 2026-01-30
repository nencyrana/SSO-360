using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.Conditionnement.Validate
{
    public class ValidateCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
        public decimal Weight { get; set; }
        public string Packaging { get; set; }
    }
}
