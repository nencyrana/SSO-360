using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductAssortmentRetail)]
    public class ProductAssortmentRetail
    {
        [Key]
        [Column("ProductAssortmentRetailId")]
        public int ProductAssortmentRetailId { get; set; }

        [Required]
        [Column("ProductAssortmentId")]
        public int ProductAssortmentId { get; set; }

        [Required]
        [MaxLength(6)]
        [Column("Sector")]
        public string Sector { get; set; }

        [Required]
        [Column("Quantity")]
        public int Quantity { get; set; }

        // Navigation property
        [ForeignKey(nameof(ProductAssortmentId))]
        public virtual ProductAssortment ProductAssortment { get; set; }
    }

}
