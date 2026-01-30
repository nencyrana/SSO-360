using Crosslog.Crossdesk360.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.RequestModels
{
    public class SendClaimMailRequest
    {
        public int MessageType { get; set; }
        public string TypeLitige { get; set; }
        public string AuthorLogin { get; set; }
        public string AuthorEmail { get; set; }
        public string Comment { get; set; }
        public int LitigeNumber { get; set; }
        public string ExternalReference { get; set; }
        public Order Order { get; set; }
        public string LitigeState { get; set; }
        public string DestinationEmail { get; set; }
        public int CustomerId { get; set; }
        public ClaimNature ClaimNature { get; set; }
        public string CustomerCode { get; set; }
    }
}
