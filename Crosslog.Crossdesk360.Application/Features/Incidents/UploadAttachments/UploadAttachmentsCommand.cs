using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UploadAttachments
{
    public class UploadAttachmentsCommand : IRequest<Result>
    {
        public IFormFile File { get; set; }
        public string claimId { get; set; }
    }
}
