using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderLine)]
    public class OrderLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderLineId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        [DefaultValue("")]
        public string OrderNumber { get; set; } = string.Empty;

        [StringLength(70)]
        public string? ProductCode { get; set; }

        [StringLength(20)]
        public string? InternStockReference { get; set; }

        public int? Quantity { get; set; }

        [Required]
        public int CurrentQuantity { get; set; } = 0;

        [Required]
        public int InitialQuantity { get; set; } = 0;

        [Required]
        public int ReturnQuantity { get; set; } = 0;

        [Required]
        public int RubbishQuantity { get; set; } = 0;

        [Required]
        public int SentQuantity { get; set; } = 0;

        [StringLength(120)]
        [DefaultValue("")]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(1)]
        [DefaultValue("0")]
        public string Present { get; set; } = "0";

        [Range(0, 100)]
        public int? CodeTVA { get; set; } = 7;

        [Column(TypeName = "decimal(8,2)")]
        public decimal? UnitPriceHT { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        [Required]
        public decimal UnitPriceTTC { get; set; } = 0.00m;

        [Column(TypeName = "decimal(4,2)")]
        public decimal? TaxRate { get; set; }

        public int? BundleQuantity { get; set; } = 0;

        [Required]
        [StringLength(20)]
        [DefaultValue("")]
        public string OrderNumberMother { get; set; } = string.Empty;

        [Column(TypeName = "decimal(8,2)")]
        [Required]
        public decimal WeeeAmount { get; set; } = 0.00m;

        [Required]
        public int SequentialNumber { get; set; } = 0;

        [StringLength(255)]
        public string? Caution { get; set; }

        [Required]
        public int Preparation { get; set; } = 0;

        [Required]
        public int BoxPreparation { get; set; } = 0;

        public int? OrderId { get; set; }

        public int? ProductId { get; set; }

        public string? Instruction { get; set; }

        [StringLength(2)]
        public string? OriginCountry { get; set; }

        [StringLength(17)]
        public string? CustomsNomenclature { get; set; }

        [Column(TypeName = "decimal(8,3)")]
        public decimal? UnitWeight { get; set; }
        public decimal? DiscountedUnitPriceTTC { get; set; }
        public decimal? DiscountedUnitPriceHT { get; set; }
    }
}
