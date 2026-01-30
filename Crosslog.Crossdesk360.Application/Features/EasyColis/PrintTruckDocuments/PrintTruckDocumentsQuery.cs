using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.PrintTruckDocuments
{
    public class PrintTruckDocumentsQuery : IRequest<Result>
    {
        public int TruckId { get; set; }
    }
}
