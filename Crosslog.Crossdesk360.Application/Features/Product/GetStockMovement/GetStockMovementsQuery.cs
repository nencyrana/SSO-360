using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovement
{
    public class GetStockMovementsQuery : IRequest<Result>
    {
        public required string ProductCode { get; set; }
    }
}
