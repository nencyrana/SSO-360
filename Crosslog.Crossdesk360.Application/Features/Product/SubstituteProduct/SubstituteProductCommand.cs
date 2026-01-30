using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.SubstituteProduct
{
    public class SubstituteProductCommand : IRequest<Result>
    {
        public required string OldProductCode { get; set; }
        public required string NewProductCode { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public required string OrderType { get; set; }
        public bool IncludeReservation { get; set; }
    }
}
