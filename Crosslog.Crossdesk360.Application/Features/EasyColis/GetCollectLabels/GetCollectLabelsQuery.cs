using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetPrintLabelGrid
{
    public class GetCollectLabelsQuery : IRequest<Result>
    {
        public string CollectNumber { get; set; }
    }
}
