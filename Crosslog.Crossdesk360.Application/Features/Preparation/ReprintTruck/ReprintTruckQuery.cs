using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintTruck
{
    public class ReprintTruckQuery : IRequest<Result>
    {
        public int TruckId { get; set; }
        public string PrinterDocumentName { get; set; }
    }
}
