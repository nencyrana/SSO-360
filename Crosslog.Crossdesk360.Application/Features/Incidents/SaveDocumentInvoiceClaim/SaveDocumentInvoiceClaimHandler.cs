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

namespace Crosslog.Crossdesk360.Application.Features.Incidents.SaveDocumentInvoiceClaim
{
    public class SaveDocumentInvoiceClaimHandler(IIncidentService incidentService, IHelperService helperService,ILogger<SaveDocumentInvoiceClaimHandler> logger)
       : IRequestHandler<SaveDocumentInvoiceClaimCommand, Result>
    {
        public async Task<Result> Handle(SaveDocumentInvoiceClaimCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            { 
                await incidentService.SaveInvoiceClaimDocumentAsync(request.ClaimId,
                    request.OrderNumber,
                    request.DocumentOriginalId,
                    request.File, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
