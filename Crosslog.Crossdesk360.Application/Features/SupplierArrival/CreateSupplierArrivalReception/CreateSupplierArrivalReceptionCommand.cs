using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.CreateSupplierArrivalReception
{
    public class CreateSupplierArrivalReceptionCommand : IRequest<Result>
    {
        public int SupplierArrivalId { get; set; }
        public bool Print { get; set; }
        public int StatusId { get; set; }
        public string? Comment { get; set; }
        public string? Reference { get; set; }
        public int NbPalette { get; set; }
        public int NbColis { get; set; }
        public int NbEnsemble { get; set; }
        public string? SupplierName { get; set; }
        public string? CustomerCode { get; set; }
        public string? Recipient { get; set; }
    }
}
