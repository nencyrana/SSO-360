using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierArrivalRetail)]
    public class SupplierArrivalRetail
    {
        public int SupplierArrivalRetailId { get; set; }

        public int SupplierArrivalId { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedLogin { get; set; } = string.Empty;

        public int State { get; set; } = 0;

        public DateTime? ReceiptDate { get; set; }

        public string? ReceiptLogin { get; set; }

        public int Type { get; set; }

        public DateTime? ActionDate { get; set; }

        public string? ReceivedDocumentURL { get; set; }
    }

}
