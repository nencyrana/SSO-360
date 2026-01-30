using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Order.CreateLitige
{
    public class CreateLitigeCommand : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string TypeLitige { get; set; }
        public string Comment { get; set; }
        public int ClaimRecipientId { get; set; }
        public string ExternalReference { get; set; } = null;
        public List<ClaimRetailResult> ClaimRetailResult { get; set; } = null;

    }
    public class ClaimRetailResult
    {
        public int ClaimRetailId { get; set; }
        public int ClaimId { get; set; }
        public int PackId { get; set; }
        public string TrackingNumber { get; set; }
        public decimal DeclaredAmount { get; set; }
        public decimal? AcceptedAmount { get; set; }
        public decimal? CarrierAmount { get; set; }
        public string PackNumber { get; set; }
    }
}
