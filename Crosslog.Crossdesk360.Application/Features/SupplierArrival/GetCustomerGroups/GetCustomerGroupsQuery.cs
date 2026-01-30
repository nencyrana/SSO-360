using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomerGroups
{
    public class GetCustomerGroupsQuery : IRequest<Result>
    {
        public string? CustomerGroupName { get; set; }
        public int? CustomerGroupTypeId { get; set; }
        public int? CustomerGroupId { get; set; }
    }
}
