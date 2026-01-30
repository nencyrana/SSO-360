using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderLineLot)]
    public class OrderLineLot
    {
        [Key]
        public int OrderLineLotId { get; set; }
        public int OrderlineId { get; set; }
        public int ProductLotId { get; set; }
        public int Quantity { get; set; }
    }
}
