using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Models;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.AddUpdateSupplierArrival
{
    public class AddUpdateSupplierArrivalCommand : IRequest<Result>
    {
        public Domain.Models.SupplierArrival SupplierArrival { get; set; }
        public SupplierArrivalContact SupplierArrivalContact { get; set; }
        public bool SendMail { get; set; }
    }

}
