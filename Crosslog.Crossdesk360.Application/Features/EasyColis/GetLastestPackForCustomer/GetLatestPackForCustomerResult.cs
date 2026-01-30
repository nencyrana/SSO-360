using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer
{
    public class GetLatestPackForCustomerResult
    {
        public int OrderId { get; set; }
        public string PackNumber { get; set; }
        public string TrackingNumber { get; set; }
        public string OrderNumber { get; set; }
        public decimal WeightEstablished { get; set; }
        public decimal Amount { get; set; }
        public string CarrierCode { get; set; }
        public string CarrierName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ParcelBarCode { get; set; }
        public string CollectName { get; set; }
    }
}
