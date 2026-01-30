using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderLineComplement)]
    public class OrderLineComplement
    {
        public int OrderLineComplementId { get; set; }
        public int OrderLineId { get; set; }
        public string Value { get; set; }
        public int Picking { get; set; }
    }
}
