using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.NewButtonClick
{
    public class CreateNewMasterPackButtonClickCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string ColisText { get; set; } = string.Empty;
        public string CarrierText { get; set; } = string.Empty;
        public string PickPointNumber { get; set; } = string.Empty;
        public string PrinterName { get; set; } = string.Empty;
    }
}
