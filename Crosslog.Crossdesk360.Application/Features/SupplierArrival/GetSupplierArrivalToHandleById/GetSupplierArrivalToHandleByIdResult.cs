using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalToHandleById
{
    public class GetSupplierArrivalToHandleByIdResult
    {
        public int SupplierArrivalId { get; set; }
        public string SupplierOrderReference { get; set; }
        public int SupplierArrivalRetailId { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public int State { get; set; }
        public DateTime ActionDate { get; set; }
        public string? Commentaire { get; set; }
    }
}
