using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.GetCustomerOrder
{
    public class GetCustomerOrderQuery : IRequest<Result>
    {
        public string CustomerName { get; set; }
        public string OrderNumber { get; set; }
        public string PostalCode { get; set; }
        public string ProductCode { get; set; }
        public string TrackingNumber { get; set; }
        public string CustomerFirstName { get; set; }
        public string ReturnNumber { get; set; }
    }
}
