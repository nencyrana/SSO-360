using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HandleLotChange
{
    public class HandleLotChangeResult: ReadLotCodeResult
    {
        public ProductLotResult ProductLot { get; set; }
}
}
