using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments
{
    public class GetClaimAttachmentsQuery : IRequest<Result>
    {
        public int ClaimId { get; set; }
    }
}
