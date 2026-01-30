using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models.GlobalTools
{
    [Table(AppConsts.Tables.StockEvent)]
    public class StockEvent
    {
        public int StockEventId { get; set; }
        public int CustomerId { get; set; }

        public string? MovementCode { get; set; } = string.Empty;
        public string? ProductCode { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Login { get; set; } = string.Empty;

        public int QuantityStock { get; set; }
        public int QuantityMovement { get; set; }
        public int QuantityVariant { get; set; }

        public string? Comment { get; set; }
        public string? LocationNumber { get; set; }
        public string? LocationNumberTarget { get; set; }
        public string? MovementId { get; set; }
        public string? ProductQualityCode { get; set; }
        public string? SupplierArrivalRetailId { get; set; }

        public DateTime? SupplierArrivalRetailDate { get; set; }

        public int Synchronized { get; set; }
    }

}
