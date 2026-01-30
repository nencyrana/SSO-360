using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Chargement.CreateNewTruckButtonClick
{
    public class CreateNewTruckButtonClickCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string CollectName { get; set; } = string.Empty;
        public string PrinterName { get; set; } = string.Empty;
    }
}
