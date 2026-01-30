using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Domain.Models;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.HandleBoxNumberChange
{
    public class HandleBoxNumberChangeResult
    {
        public string ProductString { get; set; } = string.Empty;
        public string ControleExpeditionParameter { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public List<OrderProductsResult> OrderProducts { get; set; } = new List<OrderProductsResult>();
    }

    public class OrderProductsResult : ProductEntity
    {
        public List<PickingLot> Pickinglots { get; set; } = new List<PickingLot>();
    }
}
