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
    [Table(AppConsts.Tables.OrderSerialNumber)]
    public class OrderSerialNumber
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("OrderSerialNumber")]  // Map to the original database column
        public int OrderSerialNumberId { get; set; }

        [Required]
        [Column(TypeName = "int")]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string OrderNumber { get; set; }

        [MaxLength(70)]
        [Column(TypeName = "varchar(70)")]
        public string ProductCode { get; set; }

        [Required]
        [MaxLength(150)]
        [Column(TypeName = "varchar(150)")]
        public string SerialNumber { get; set; }

        [Column(TypeName = "int")]
        public int? Picking { get; set; }

        [MaxLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Comment { get; set; }
    }
}
