using Crosslog.Crossdesk360.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.ProductSheet.GetProductSheetDDL
{
    public class ProductSheetDDLResponse
    {
        public List<ItemListResult> ddlEmplacement { get; set; }
        public List<ItemListResult> ddlTypeFacturation { get; set; }
        public List<ProductAssortment> ddlProductAssortment { get; set; }
        public List<String> ddlSectorPicking { get; set; }
    }
}
