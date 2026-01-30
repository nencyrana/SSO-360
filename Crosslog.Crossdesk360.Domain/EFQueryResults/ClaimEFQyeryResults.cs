using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class ClaimEFQyeryResults
    {
        public string? LastName { get; set; }
        public string? ZipCode { get; set; }
        public string? BrandName { get; set; }
        public string? PackNumber { get; set; }
        public int? BrandId { get; set; }

        public int? ClaimCategoryId { get; set; }
        public string? ClaimCategoryLabel { get; set; }
        public string? NatureName { get; set; }

        public int? OwnerAuthenticationUserId { get; set; }
        public string? NatureCode { get; set; }

        public int? ClaimId { get; set; }
        public int? CustomerId { get; set; }
        public string? Comment { get; set; }

        public int? ClaimRecipientId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Login { get; set; }
        public string? OrderNumber { get; set; }

        public Guid? CustomerInvoiceId { get; set; }
        public Guid? CarrierInvoiceId { get; set; }

        public int? State { get; set; }
        public int? StateCode { get; set; }
        public string? ExternalReference { get; set; }
    }
}
