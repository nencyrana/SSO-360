using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetDataForSubstitution
{
    public class GetDataForSubstitutionQuery : IRequest<Result>
    {
        public string ProductCode { get; set; }
    }
}
