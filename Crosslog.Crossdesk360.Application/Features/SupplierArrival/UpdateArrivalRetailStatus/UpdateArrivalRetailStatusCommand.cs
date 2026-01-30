using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateArrivalRetailStatus
{
    public class UpdateArrivalRetailStatusCommand: IRequest<Result>
    {
        public List<int> ArrivalRetailIds { get; set; } = new();
        public int StatusId { get; set; }
    }
}
