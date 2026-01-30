using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer
{
    public class GetTrucksForCustomerQuery : IRequest<Result>
    {
        public int Limit { get; set; } = 200;
    }
}
