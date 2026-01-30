using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders
{
    public class IdentificationOrderQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public List<string> ProductsCodes { get; set; } = new List<string>();
        public string ProductLabel { get; set; } = string.Empty;
        public int? ArrivalId { get; set; }
    }
}
