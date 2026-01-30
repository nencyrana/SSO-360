using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomersOfWarehouse
{
    public class GetCustomersOfWarehouseQuery
    {
        public int WarehouseId { get; set; }
        public bool InternalCustomers { get; set; }
        public bool ConsiderTestCustomersIfNoCustomerGroupIsSelected { get; set; } = true;
        public int? CustomerGroupId { get; set; }
    }
}
