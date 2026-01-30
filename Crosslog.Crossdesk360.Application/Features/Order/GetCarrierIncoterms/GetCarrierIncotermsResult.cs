using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms
{
    public class GetCarrierIncotermsResult
    {
        public int CarrierIncotermId { get; set; }
        public int CarrierId { get; set; }
        public string IncotermInternal { get; set; }
        public string Name { get; set; }
        public string IncotermCarrier { get; set; }
    }
}
