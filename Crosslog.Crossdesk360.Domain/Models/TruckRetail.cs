using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.TruckRetail)]
    public class TruckRetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TruckRetailId { get; set; }

        [Required]
        public int TruckId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int PackCount { get; set; }

        [StringLength(36)]
        public string? DocumentId { get; set; }


        [ForeignKey(nameof(TruckId))]
        public virtual Truck? Truck { get; set; }
    }
}
