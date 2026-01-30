using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ClaimReminder)]
    public class ClaimReminder
    {
        public int ClaimReminderId { get; set; }
        public int ClaimId { get; set; }
        public int AuthenticationUserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ReminderDate { get; set; }
        public string Comment { get; set; } = string.Empty;

    }

}
