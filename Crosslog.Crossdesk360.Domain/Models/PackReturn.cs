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
    [Table(AppConsts.Tables.PackReturn)]
    public class PackReturn
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PackReturnId")]
        public int PackReturnId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("OrderNumber")]
        public string OrderNumber { get; set; }

        [StringLength(30)]
        [Column("PackNumber")]
        public string? PackNumber { get; set; }

        [StringLength(30)]
        [Column("TrackingNumber")]
        public string? TrackingNumber { get; set; }

        [Required]
        [StringLength(3)]
        [Column("CarrierCode")]
        public string CarrierCode { get; set; }

        [Column("PackStateId")]
        public int? PackStateId { get; set; }

        [Column("Weight")]
        public decimal? Weight { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Column("DeclaredDate")]
        public DateTime? DeclaredDate { get; set; }

        [StringLength(36)]
        [Column("ParcelId")]
        public string? ParcelId { get; set; }

        [Column("UsageDate")]
        public DateTime? UsageDate { get; set; }

        [Column("DeliveryDate")]
        public DateTime? DeliveryDate { get; set; }
    }
}
