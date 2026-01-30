using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimReminder
{
    public class AddClaimReminderCommand : IRequest<Result>
    {
        public int ClaimId { get; set; }
        public DateTime ReminderDate { get; set; }
        public string ReminderComment { get; set; }
    }
}
