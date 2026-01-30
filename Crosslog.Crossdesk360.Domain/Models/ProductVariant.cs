using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.ProductVariant)]
    public class ProductVariant
    {
        [Key]
        [Column("ProductVariantId")]
        public int ProductVariantId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Column("ProductCode", TypeName = "varchar(70)")]
        [MaxLength(70)]
        public string? ProductCode { get; set; }

        [Required]
        [Column("ProductVariantCode", TypeName = "varchar(20)")]
        [MaxLength(20)]
        public string ProductVariantCode { get; set; }

        [Required]
        [Column("Label", TypeName = "varchar(30)")]
        [MaxLength(30)]
        public string Label { get; set; }

        [Required]
        [Column("Quantity")]
        public int Quantity { get; set; }
    }

}
