using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SupplierArrivalCommunication)]
    public class SupplierArrivalCommunication
    {
        [Key]
        public int SupplierArrivalCommunicationId { get; set; }

        [Required]
        public int SupplierArrivalRetailId { get; set; }

        [Required]
        public string Login { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public int Type { get; set; }

        //[ForeignKey("SupplierArrivalRetailId")]
        //public virtual SupplierArrivalRetail SupplierArrivalRetail { get; set; } = null!;
    }
}
