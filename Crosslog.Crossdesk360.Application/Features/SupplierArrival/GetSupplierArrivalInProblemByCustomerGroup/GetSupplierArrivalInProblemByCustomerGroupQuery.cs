using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblemByCustomerGroup
{
    public class GetSupplierArrivalInProblemByCustomerGroupQuery: IRequest<Result>
    {
        public int State { get; set; }
        public int? CustomerGroupId { get; set; } = null;
        public int WarehouseId { get; set; }
    }
}
