using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseArrival
{
    public class CloseArrivalCommand : IRequest<Result>
    {
        public int ArrivalRetailId { get; set; }
    }
}
