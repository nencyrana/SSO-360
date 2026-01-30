using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateSupplierArrivalStatus
{
    public class UpdateSupplierArrivalStatusCommand : IRequest<Result>
    {
        public List<int> SupplierArrivalIds { get; set; }
        public int StatusId { get; set; }
        public string? Comment { get; set; }
    }
}
