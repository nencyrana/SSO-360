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
    [Table(AppConsts.Tables.CarrierService)]
    public class CarrierService
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CarrierServiceId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(3)]
        public string CarrierCode { get; set; }

        [StringLength(20)]
        public string? LowerZip { get; set; }

        [StringLength(20)]
        public string? UpperZip { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal LowerAmount { get; set; } 
        [Column(TypeName = "decimal(12,2)")]
        public decimal UpperAmount { get; set; } 
        [Column(TypeName = "decimal(9,3)")]
        public decimal? LowerWeight { get; set; }

        [Column(TypeName = "decimal(9,3)")]
        public decimal? UpperWeight { get; set; }

        [StringLength(30)]
        public string CountryCode { get; set; } 

        [StringLength(60)]
        public string ServiceName { get; set; } 

        public int CompanyFlag { get; set; } 

        public int? PhoneFlag { get; set; }

        public int? ProductNatureId { get; set; }

        public int? OrderNatureId { get; set; }

        public int? BrandId { get; set; }

        public short Score { get; set; } 

        public short? PlanningBlockedDelay { get; set; }

        public byte CustomerCarrier { get; set; } 

        public short ParcelingType { get; set; } 

        [StringLength(10)]
        public string? ExternalCarrierCode { get; set; }

        public short ApplyExpeditionRetention { get; set; } 

        //// Navigation properties for foreign keys (optional)
        //[ForeignKey("ProductNatureId")]
        //public virtual ProductNature? ProductNature { get; set; }

        //[ForeignKey("OrderNatureId")]
        //public virtual OrderNature? OrderNature { get; set; }

        //[ForeignKey("BrandId")]
        //public virtual Brand? Brand { get; set; }
    }
}
