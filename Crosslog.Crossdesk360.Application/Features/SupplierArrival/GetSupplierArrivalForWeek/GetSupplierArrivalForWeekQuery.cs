using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForWeek
{
    public class GetSupplierArrivalForWeekQuery : IRequest<Result>
    {
        public int Week { get; set; }
        public int Year { get; set; }
        public int WarehouseId { get; set; }
    }
}
