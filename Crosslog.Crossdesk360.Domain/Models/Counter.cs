using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Counter)]
    public class Counter
    {
        public int CounterId { get; set; }
        public int? WarehouseId { get; set; }
        public int Value { get; set; }
        public int? CustomerId { get; set; }
        public string Code { get; set; }
    }
}
