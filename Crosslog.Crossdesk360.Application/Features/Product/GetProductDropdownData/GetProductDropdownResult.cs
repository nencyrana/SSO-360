using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductDropdownData
{
    public class GetProductDropdownResult
    {
        public List<ItemListResult> LifeCycles { get; set; }
        public List<ItemListResult> ProductTypes { get; set; }
        public List<ItemListResult> ProductCategories { get; set; }
        public List<ItemListResult> TvaCodes { get; set; }

    }
}
