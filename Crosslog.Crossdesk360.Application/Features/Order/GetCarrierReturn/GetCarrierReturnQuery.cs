using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetCarrierReturn
{
    public class GetCarrierReturnQuery : IRequest<Result>
    {
        public string CountryCode { get; set; }
    }
}
