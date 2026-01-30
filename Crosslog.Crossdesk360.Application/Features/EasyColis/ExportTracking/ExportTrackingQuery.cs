using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.ExportTracking
{
    public class ExportTrackingQuery : IRequest<Result>
    {
        public int TruckId { get; set; }
    }
}
