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
    [Table(AppConsts.Tables.StockMovement)]
    public class StockMovement
    {
        [Key]
        [Column("StockMovementId")]
        public int StockMovementId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [Column("Code")]
        public string Code { get; set; }

        [Required]
        [Column("Date")]
        public DateTime Date { get; set; }

        [Required]
        [Column("Type")]
        public int Type { get; set; }

        [Column("Quantity")]
        public int? Quantity { get; set; }

    }
}
