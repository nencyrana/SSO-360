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
    [Table(AppConsts.Tables.Location)]
    public class Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationId { get; set; }

        [Required]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? Code { get; set; } 

        [Required]
        [StringLength(1)]
        [Column(TypeName = "char(1)")]
        public string Type { get; set; } 

        public int? CustomerId { get; set; }

        [Required]
        public int WarehouseId { get; set; } 

        [StringLength(70)]
        [Column(TypeName = "varchar(70)")]
        public string? ProductCode { get; set; }

        [StringLength(6)]
        [Column(TypeName = "varchar(6)")]
        public string? Sector { get; set; }

        public int? PickingOrder { get; set; }

        [Required]
        public int Quantity { get; set; } 

        [Required]
        public int ReservedQuantity { get; set; } 

        [Required]
        public int TransfertQuantity { get; set; } 

        [Required]
        [StringLength(25)]
        [Column(TypeName = "varchar(25)")]
        public string?UpdatedLogin { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }

        [Required]
        public int Reserve { get; set; } 

        [Required]
        public int Full { get; set; } 

        public int? ProductLotId { get; set; }

        public int? ProductVariantId { get; set; }

        [Required]
        public int ZoneId { get; set; } 

        public int? ZoneDynamicId { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Ratio { get; set; } 

        public int? CustomsDeclarationId { get; set; }

        public int? CustomsClearanceId { get; set; }

        public DateTime? OrderedDate { get; set; }

    }
}
