using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.CheckCollectRequest
{
    public class CheckCollectRequestQuery : IRequest<Result>
    {
        public string Date { get; set; }
        public decimal TotalWeight { get; set; }
        public int NoOfPackages { get; set; }

        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string ContactName { get; set; }
        public string PhoneNumber { get; set; }
        public string CompanyName { get; set; }
    }
}
