using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.PickingLot)]
    public class PickingLot
    {
        public int PickingLotId { get; set; }
        public int CustomerId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string ProductLotCode { get; set; } = string.Empty;
        public string? ProductCode { get; set; }
    }
}
