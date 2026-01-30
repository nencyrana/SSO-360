using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalsToHandle
{
    public class GetSupplierArrivalsToHandleResult
    {
        public int SupplierArrivalId { get; set; }
        public string SupplierOrderReference { get; set; }
        public string CustomerName { get; set; }
        public string SupplierName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public DateTime ActionDate { get; set; }
        public int PaletteCount { get; set; }
        public int PackCount { get; set; }
        public int NbAttente { get; set; }
        public int NbProbleme { get; set; }
        public int NbRetard { get; set; }
        public int NbTotal { get; set; }
        public string? CustomerGroupNames { get; set; }
    }
}
