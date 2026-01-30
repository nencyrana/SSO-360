using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    [Keyless]
    public class ClaimForCustomersEFQueryResult
    {
        public string? BrandName { get; set; }
        public int? BrandId { get; set; }
        public string? NatureName { get; set; }
        public string? Recipient { get; set; }
        public string? Attribution { get; set; }
        public int? ClaimId { get; set; }
        public string? Number { get; set; }
        public string OrderNumber { get; set; }
        public int? GlobalState { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? LastName { get; set; }
        public string? ZipCode { get; set; }
        public int? OrderState { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? Login { get; set; }
        public string? Comment { get; set; }
        public string? Tracking { get; set; }
        public string? PackNumber { get; set; }
        public string? State { get; set; }
        public string? CarrierName { get; set; }
        public string? CountryName { get; set; }
    }
}
