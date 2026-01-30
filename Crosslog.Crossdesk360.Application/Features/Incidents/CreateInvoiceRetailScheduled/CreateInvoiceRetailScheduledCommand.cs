using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.CreateInvoiceRetailScheduled
{
    public class CreateInvoiceRetailScheduledCommand:IRequest<Result>
    {
        public CreateInvoiceRetailScheduledModal[] CreateInvoiceRetailScheduledModals { get; set; }
    }

    public class CreateInvoiceRetailScheduledModal
    {
        public string SurchargeCode { get; set; }

        public string? Description { get; set; }

        public string OrderNumber { get; set; }

        public decimal? Price { get; set; }

        public string? TypeHP { get; set; }
    }


}
