using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrders
{
    public class GetOrdersQuery : IRequest<Result>
    {
        public string CarrierCode { get; set; }
        public string PackNumber { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string OrderState { get; set; }
        public string ZipCode { get; set; }
        public DateTime? DateCreaDebut { get; set; }
        public DateTime? DateCreaFin { get; set; }
        public int Limit { get; set; }
        public DateTime? DateEtatDebut { get; set; }
        public DateTime? DateEtatFin { get; set; }
        public string Facture { get; set; }
        public string ProductCode { get; set; }
        public string? BrandCode { get; set; }
        public string CountryCode { get; set; }
        public int Origine { get; set; }
        public string Login { get; set; }
        public int AuthenticationUserId { get; set; }
        public string HouseAirWaybillCode { get; set; }
        public string Company { get; set; }
        public int ShowBrand { get; set; }
        public string Blocked { get; set; }
        public string OrderNumberMother { get; set; }
        public bool PartialOrder { get; set; } = false;
        public string AuthorizationNumberPallet { get; set; } = string.Empty;
        public string AuthorizationNumber { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;
        public string ExternalNumber { get; set; } = string.Empty;
        public string SaleCode { get; set; } = string.Empty;
        public bool QuickSearch { get; set; } = false;
    }
}
