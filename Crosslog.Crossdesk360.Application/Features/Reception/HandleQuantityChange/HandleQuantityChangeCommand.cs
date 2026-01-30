using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HandleQuantityChange
{
    public class HandleQuantityChangeCommand: IRequest<Result>
    {
        public int QuantityAvailable { get; set; }
        public int CrossdockingQuantity { get; set; }
        public string ProductCode { get; set; }
        public string Number { get; set; }
    }
}
