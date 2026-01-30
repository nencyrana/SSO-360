using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetSerials
{
    public class GetSerialsQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
    }
}
