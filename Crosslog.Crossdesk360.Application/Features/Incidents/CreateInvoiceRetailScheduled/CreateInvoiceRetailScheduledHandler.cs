using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Incidents.UpdateClaimDestinataire;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.CreateInvoiceRetailScheduled
{
    public class CreateInvoiceRetailScheduledHandler(IIncidentService incidentService, IHelperService helperService, ILogger<CreateInvoiceRetailScheduledHandler> logger)
   : IRequestHandler<CreateInvoiceRetailScheduledCommand, Result>
    {
        public async Task<Result> Handle(CreateInvoiceRetailScheduledCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await incidentService.CreateInvoiceRetailScheduledAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
