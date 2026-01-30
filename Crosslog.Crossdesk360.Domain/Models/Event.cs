using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Event)]
    public class Event
    {
        [Key]
        [Column("EventId")]
        public int EventId { get; set; }

        [Column("CustomerId")]
        public int? CustomerId { get; set; }

        [Column("OrderNumber")]
        [StringLength(20)]
        public string OrderNumber { get; set; }

        [Column("Code")]
        [StringLength(2)]
        public string Code { get; set; }

        [Column("Date")]
        public DateTime? Date { get; set; }

        [Column("Comment")]
        public string Comment { get; set; }

        [Column("Time")]
        public TimeSpan? Time { get; set; }

        [Column("OperatorLogin")]
        [StringLength(30)]
        public string OperatorLogin { get; set; }

        [Column("OrderState")]
        [StringLength(20)]
        public string OrderState { get; set; }

        [Column("LockCode")]
        [StringLength(1)]
        public string LockCode { get; set; }

        [Column("StateDate")]
        public DateTime? StateDate { get; set; }

        [Column("StateTime")]
        public TimeSpan StateTime { get; set; } 

        [Column("Synchronized")]
        public int Synchronized { get; set; } 

        [Column("NotificationSms")]
        public int NotificationSms { get; set; } 

        [Column("NotificationMail")]
        public int NotificationMail { get; set; } 

        [Column("EventNotificationExecuted")]
        public short EventNotificationExecuted { get; set; } 

        [Column("CountryId")]
        public int? CountryId { get; set; }
    }
}
