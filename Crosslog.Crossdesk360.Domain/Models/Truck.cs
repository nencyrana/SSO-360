using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Truck)]
    public class Truck
    {
        [Key]
        [Column("TruckId")]
        public int TruckId { get; set; }

        [Column("WarehouseId")]
        public int? WarehouseId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("CollectName")]
        public string CollectName { get; set; } = "";

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Column("State")]
        public int State { get; set; } = 0;

        [Required]
        [Column("Type")]
        public int Type { get; set; } = 0;

        [StringLength(25)]
        [Column("LicencePlate")]
        public string? LicencePlate { get; set; }

        [StringLength(30)]
        [Column("SealNumber")]
        public string? SealNumber { get; set; }

        [StringLength(36)]
        [Column("DocumentId")]
        public string? DocumentId { get; set; }

        [Column("DeclaredDate")]
        public DateTime? DeclaredDate { get; set; }

        [Column("FinishDeclareDate")]
        public DateTime? FinishDeclareDate { get; set; }

        public ICollection<TruckRetail> TruckRetails { get; set; }
    }
}
