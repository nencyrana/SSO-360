using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.RequestInvoiceSendMail
{
    public class RequestInvoiceSendMailHandler(IIncidentService incidentService,IHelperService helperService, ILogger<RequestInvoiceSendMailHandler> logger)
        : IRequestHandler<RequestInvoiceSendMailCommand, Result>
    {
        public async Task<Result> Handle(RequestInvoiceSendMailCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await incidentService.SendInvoiceEmailAsync(
                    request.ClaimId,
                    request.OrderNumber,
                    request.CustomerName,cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
