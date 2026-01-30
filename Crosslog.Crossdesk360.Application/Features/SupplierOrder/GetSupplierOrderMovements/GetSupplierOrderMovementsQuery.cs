using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements
{
    public class GetSupplierOrderMovementsQuery : IRequest<Result>
    {
        public string OrderNumber { get; set; }
    }
}
