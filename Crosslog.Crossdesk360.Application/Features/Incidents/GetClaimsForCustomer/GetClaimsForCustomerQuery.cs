using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer
{
    public class GetClaimsForCustomerQuery : IRequest<Result>
    {
        public int? TopX { get; set; }
        public int? ClaimState { get; set; }
        public string? ClaimId { get; set; }
        public string? OrderNumber { get; set; }
        public string? TrackingNumber { get; set; }
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string? CountryCode { get; set; }
    }
}
