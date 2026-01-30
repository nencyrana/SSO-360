using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UpdateLitigeState
{
    public class UpdateLitigeStateCommand: IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string ClaimNumber { get; set; }
        public string Comment { get; set; }
        public string ClaimStateCode { get; set; }
        public string Designation { get; set; }
        public int Responsability { get; set; }
        public int ChargesShipping { get; set; }
        public int ChargesPacking { get; set; }
        public int ChargesReturn { get; set; }
        public int ChargesGiftPacking { get; set; }
        public int ChargesProductsType { get; set; }
        public string ChargesProductsAmount { get; set; }
        public int HorsDelais { get; set; }
        public int Origine { get; set; }
        public int OnHold { get; set; }
        public string TypeLitige { get; set; }
        public List<ClaimRetailResult> ClaimRetailResult { get; set; } = new();
    }

}