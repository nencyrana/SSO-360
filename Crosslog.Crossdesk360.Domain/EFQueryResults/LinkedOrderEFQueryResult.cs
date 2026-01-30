using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class LinkedOrderEFQueryResult
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string OrderNumber { get; set; }
        public string OrderNumberMother { get; set; }
        public string CarrierName { get; set; }
        public string CarrierCode { get; set; }
        public string StateCode { get; set; }
        public DateTime OrderDate { get; set; }
        public string BrandCode { get; set; }
        public string BrandName { get; set; }
        public string LastName { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string StateText { get; set; }
    }
}
