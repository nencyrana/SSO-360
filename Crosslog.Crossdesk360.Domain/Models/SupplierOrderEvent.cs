using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierOrderEvent)]
    public class SupplierOrderEvent
    {
        [Key]
        public int SupplierOrderEventId { get; set; }

        public int CustomerId { get; set; }

        [MaxLength(20)]
        public string OrderNumber { get; set; }

        [MaxLength(2)]
        public string Code { get; set; }

        public DateTime CreatedDate { get; set; }

        [MaxLength(25)]
        public string CreatedLogin { get; set; }

        [MaxLength(3)]
        public string State { get; set; }

        [MaxLength(255)]
        public string Comment { get; set; }

        public int Synchronized { get; set; }
    }

}
