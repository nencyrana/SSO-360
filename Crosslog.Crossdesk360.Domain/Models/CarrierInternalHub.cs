using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CarrierInternalHub)]
    public class CarrierInternalHub
    {
        public int CarrierInternalHubId { get; set; }
        public int WarehouseId { get; set; }
        public string CollectName { get; set; }
    }
}
