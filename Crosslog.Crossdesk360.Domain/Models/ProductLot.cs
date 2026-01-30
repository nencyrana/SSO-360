using Microsoft.EntityFrameworkCore;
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
    [Table(AppConsts.Tables.ProductLot)]
    public class ProductLot
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductLotId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("ProductLotCode", TypeName = "varchar(20)")]
        public string ProductLotCode { get; set; } 

        [Required]
        [Column("ExpiredDate", TypeName = "date")]
        public DateTime ExpiredDate { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; } 

        [StringLength(70)]
        [Column("ProductCode", TypeName = "varchar(70)")]
        public string? ProductCode { get; set; }

        [Required]
        [Column("ReceiptQuantity")]
        public int ReceiptQuantity { get; set; } 

        [Required]
        [Column("ReceiptReserveQuantity")]
        public int ReceiptReserveQuantity { get; set; } 

        [Required]
        [Column("ReceiptRebutQuantity")]
        public int ReceiptRebutQuantity { get; set; } 

        [Required]
        [Column("ReceiptTransfertQuantity")]
        public int ReceiptTransfertQuantity { get; set; } 

        [Required]
        [Column("ExpiredQuantity")]
        public short ExpiredQuantity { get; set; } 
    }
}
