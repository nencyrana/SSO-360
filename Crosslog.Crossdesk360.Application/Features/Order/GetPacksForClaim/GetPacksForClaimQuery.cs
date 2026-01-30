using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPacksForClaim
{
    public class GetPacksForClaimQuery:IRequest<Result>
    {
        public string ClaimMature {  get; set; }
        public string OrderNumber { get; set; }
    }
}
