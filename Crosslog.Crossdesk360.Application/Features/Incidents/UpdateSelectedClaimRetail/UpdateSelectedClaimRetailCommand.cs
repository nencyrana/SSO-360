using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UpdateSelectedClaimRetail
{
    public class UpdateSelectedClaimRetailCommand : IRequest<Result>
    {
        public int claimId { get; set; }
        public List<PackResult> SelectedValues { get; set; }
        public List<PackResult> UnselectedValues { get; set; }
    }
}
