using MediatR;
using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem
{
    public class GetSupplierArrivalInProblemQuery : IRequest<Result>
    {
        public int State { get; set; }
        public int? CustomerGroupId { get; set; } = null;
        public bool IsByCustomerGroup { get; set; }
    }
} 