using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.EditPackageList
{
    public class EditPackageListResult
    {
        public List<ClaimRetailResult> ClaimRetails { get; set; }
        public List<ClaimRetailResult> ClaimReturnRetails { get; set; }
        public List<PackResult> ClaimRetailUpdate { get; set; }
    }
}
