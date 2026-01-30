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
    [Table(AppConsts.Tables.StockVerification)]
    public class StockVerification
    {
        [Key]
        [Column("StockVerificationId")]
        public int StockVerificationId { get; set; }

        [Column("CustomerId")]
        [Required]
        [Range(0, int.MaxValue)]
        public int CustomerId { get; set; }

        [Column("GroupNumber")]
        [Required]
        [Range(0, int.MaxValue)]
        public int GroupNumber { get; set; }

        [Column("LocationId")]
        public int? LocationId { get; set; }

        [Column("ProductCode")]
        [StringLength(70)]
        public string? ProductCode { get; set; }

        [Column("Quantity")]
        public int? Quantity { get; set; }

        [Column("QuantityReal")]
        public int? QuantityReal { get; set; }

        [Column("State")]
        [Required]
        [Range(0, int.MaxValue)]
        public int State { get; set; }

        [Column("Type")]
        [Required]
        [Range(0, int.MaxValue)]
        public int Type { get; set; }

        [Column("Login")]
        [StringLength(30)]
        public string? Login { get; set; }

        [Column("CreatedDate")]
        [Required]
        public DateTime CreatedDate { get; set; }

        [Column("FinishedDate")]
        public DateTime? FinishedDate { get; set; }

        [Column("ExternalCode")]
        [StringLength(30)]
        public string? ExternalCode { get; set; }

        [Column("BarCode")]
        [StringLength(60)]
        public string? BarCode { get; set; }

        [Column("BarCodeInternal")]
        [StringLength(60)]
        public string? BarCodeInternal { get; set; }

        [Column("CreatedLogin")]
        [StringLength(30)]
        public string? CreatedLogin { get; set; }

        [Column("Origin")]
        public int? Origin { get; set; }
    }
}
