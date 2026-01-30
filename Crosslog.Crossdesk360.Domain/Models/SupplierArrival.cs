using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierArrival)]
    public class SupplierArrival
    {
        public int SupplierArrivalId { get; set; }

        public int? SupplierArrivalContactId { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedLogin { get; set; } = string.Empty;

        public int WarehouseId { get; set; }

        public int CustomerId { get; set; }

        public int State { get; set; } = 0;

        public DateTime AppointmentDate { get; set; }

        public int PaletteCount { get; set; } = 0;

        public int PackCount { get; set; } = 0;

        public int ReferenceCount { get; set; } = 0;

        public int ProductCount { get; set; } = 0;

        public string SupplierName { get; set; } = string.Empty;

        public string? CarrierName { get; set; }

        public int? GateNumber { get; set; }

        public string? Comment { get; set; }

        public string? SupplierOrderReference { get; set; }
    }

}
