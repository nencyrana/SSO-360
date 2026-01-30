using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.PreTri.ProductCodeChange
{
    public class PreTriProductCodeChangeCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
