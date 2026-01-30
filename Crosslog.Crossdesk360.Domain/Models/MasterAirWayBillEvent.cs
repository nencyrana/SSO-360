using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.MasterAirWayBillEvent)]
    public class MasterAirWayBillEvent
    {
        public int MasterAirWayBillEventId { get; set; }

        public int MasterAirWayBillId { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedLogin { get; set; } = string.Empty;

        public int State { get; set; }

        public MasterAirWayBill? MasterAirWayBill { get; set; }
    }
}
