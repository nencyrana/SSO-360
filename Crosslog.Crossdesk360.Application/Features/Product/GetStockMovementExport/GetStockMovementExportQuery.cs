using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetStockMovementExport
{
    public class GetStockMovementExportQuery : IRequest<Result>
    {
        public string? ProductCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
