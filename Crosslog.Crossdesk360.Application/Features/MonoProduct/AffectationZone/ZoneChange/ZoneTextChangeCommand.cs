using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneChange
{
    public class ZoneTextChangeCommand : IRequest<Result>
    {
        public int WarehouseId { get; set; }
        public string ProductCode { get; set; }
        public string Zone { get; set; }
    }
}
