using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class BillingResult
    {
        public class PackClaimDeclarationResult
        {
            public string PackNumber { get; set; } = default!;
            public decimal DeclarationValue { get; set; }
            public decimal CalculateCarrierValue { get; set; }
            public string TrackingNumber { get; set; } = default!;
            public decimal DeclaredAmount { get; set; }
            public decimal CarrierAmount { get; set; }
        }
    }
}
