using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.MasterPack)]
    public class MasterPack
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MasterPackId { get; set; }

        public int? WarehouseId { get; set; }

        [StringLength(20)]
        public string? Code { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string CollectName { get; set; } = " ";

        [Required]
        [StringLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string TrackingNumber { get; set; } = " ";

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        public int? TruckId { get; set; }

        [StringLength(10)]
        public string? PickupPointNumber { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Height { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Width { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Length { get; set; } = 0.00m;

        public int? PackageTypeId { get; set; }

        [Required]
        public int IsVirtual { get; set; } = 0;
    }
}
