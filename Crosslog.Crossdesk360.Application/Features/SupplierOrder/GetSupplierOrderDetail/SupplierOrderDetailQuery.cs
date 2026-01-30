using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderDetail
{
    public class SupplierOrderDetailQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
