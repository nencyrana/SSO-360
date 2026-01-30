using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetSupplierOrderRetail
{
    public class GetSupplierOrderRetailQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
        public string ProductCode { get; set; }
        public string ProductLabel { get; set; }
    }
}
