using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById
{
    public class GetSupplierArrivalByIdQuery: IRequest<Result>
    {
        public int ArrivalRetailId { get; set; }
    }
}
