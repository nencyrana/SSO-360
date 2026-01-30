using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class StockVerificationEFQueryResult
    {
        public int StockVerificationId { get; set; }
        public int GroupNumber { get; set; }
        public int CustomerId { get; set; }
        public string? ProductCode { get; set; }
        public string? ExternalCode { get; set; }
        public string? BarCode { get; set; }
        public string? BarCodeInternal { get; set; }
        public int? Quantity { get; set; }
        public int? QuantityReal { get; set; }
        public int? LocationId { get; set; }    
        public string? Location { get; set; }
        public int? Type { get; set; }
        public string? Login { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
    }
}
