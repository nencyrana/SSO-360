using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.ValidateTriClick
{
    public class ValidateTriClickCommand : IRequest<Result>
    {
        public string ColisText { get; set; } = string.Empty;
        public string ZoneParam { get; set; } = string.Empty;
        public string ZoneText { get; set; } = string.Empty;
        public string CarrierText { get; set; } = string.Empty;
        public string PickPointNumber { get; set; } = string.Empty;
    }
}
