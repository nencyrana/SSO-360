using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms
{
    public class GetCarrierIncotermsQuery:IRequest<Result>
    {
        public string CarrierCode { get; set; }
        public string CountryCode { get; set; }
    }
}
