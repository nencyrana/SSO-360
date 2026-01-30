using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact
{
    public class GetSupplierArrivalContactQuery : IRequest<Result>
    {
        public int customerId { get; set; }
    }
}
