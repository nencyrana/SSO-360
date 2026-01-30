using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.RequestInvoiceSendMail
{
    public class RequestInvoiceSendMailCommand : IRequest<Result>
    {
        public int ClaimId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
    }
}
