using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForDay
{
    public class GetSupplierArrivalForDayQuery : IRequest<Result>
    {
        public string AppointmentDate { get; set; }
        public int WarehouseId { get; set; }
        public int? CustomerGroupId { get; set; }
    }
}
