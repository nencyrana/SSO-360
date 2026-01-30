using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.SaveDocumentInvoiceClaim
{
    public class SaveDocumentInvoiceClaimCommand : IRequest<Result>
    {
        public string ClaimId { get; set; }
        public string OrderNumber { get; set; }
        public string? DocumentOriginalId { get; set; }

        [FromForm(Name = "File")]
        public IFormFile File { get; set; }
    }
}
