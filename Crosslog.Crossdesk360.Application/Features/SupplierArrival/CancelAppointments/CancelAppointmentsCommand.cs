using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.CancelAppointments
{
    public class CancelAppointmentsCommand : IRequest<Result>
    {
        public string Date { get; set; }
        public int WarehouseId { get; set; }
        public int? CustomerGroupId { get; set; }
    }

}
