using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines
{
    public class GetSupplierOrderLinesQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
