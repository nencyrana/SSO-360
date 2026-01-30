using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.StockSupportProduct)]
    public class StockSupportProduct
    {
        [Key]
        [Column("StockSupportProductId")]
        public int StockSupportProductId { get; set; }

        [Required]
        [Column("StockSupportId")]
        public int StockSupportId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [Column("ProductId")]
        public int ProductId { get; set; }

        [Column("ProductLotId")]
        public int? ProductLotId { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("UniqueIdentifier")]
        [MaxLength(255)]
        public string? UniqueIdentifier { get; set; }

        [Required]
        [Column("Quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("Deleted")]
        public bool Deleted { get; set; } = false;

        [Column("CreatedLogin")]
        [MaxLength(50)]
        public string? CreatedLogin { get; set; }

        [Column("LastModifLogin")]
        [MaxLength(50)]
        public string? LastModifLogin { get; set; }

        [Column("LastModifDate")]
        public DateTime? LastModifDate { get; set; }
    }
}
