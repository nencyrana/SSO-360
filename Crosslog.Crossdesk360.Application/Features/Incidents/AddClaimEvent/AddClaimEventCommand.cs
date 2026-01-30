using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimEvent
{
    public class AddClaimEventCommand : IRequest<Result>
    {
        public int ClaimId { get; set; }
        public string StateCode { get; set; }
        public string Login { get; set;}
        public string Comment { get; set;}
        public int Origine { get; set; }
        public int GlobalState { get; set; }
        public string OrderNumber { get; set; }
        public string TypeLitige { get; set; }
    }
}
