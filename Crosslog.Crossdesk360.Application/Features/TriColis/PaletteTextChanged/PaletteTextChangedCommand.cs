using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.PaletteTextChanged
{
    public class PaletteTextChangedCommand : IRequest<Result>
    {
        public string PaletteText { get; set; } = string.Empty;
        public string ColisText { get; set; } = string.Empty;
        public string ZoneParam { get; set; } = string.Empty;
        public string ZoneText { get; set; } = string.Empty;
        public string CarrierText { get; set; } = string.Empty;
        public string PickPointNumber { get; set; } = string.Empty;
    }
}
