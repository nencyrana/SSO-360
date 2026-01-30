using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments
{
    public class GetClaimAttachmentsResult
    {
        public string FileName { get; set; }        
        public string Base64 { get; set; }         
        public string ContentType { get; set; }
    }
}
