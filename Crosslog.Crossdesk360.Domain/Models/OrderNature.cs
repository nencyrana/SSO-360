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
    [Table(AppConsts.Tables.OrderNature)]
    public class OrderNature
    {
        [Key]
        [Column("OrderNatureId")]
        public int OrderNatureId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(1)]
        [Column("Code")]
        public string Code { get; set; }

        [Required]
        [StringLength(45)]
        [Column("Label")]
        public string Label { get; set; }

        [Required]
        [Column("Active")]
        public int Active { get; set; } = 1;

        [Required]
        [Column("SerieCount")]
        public int SerieCount { get; set; } = 0;

        [Required]
        [Column("Score")]
        public int Score { get; set; } = 0;

        [Column("MasterOrderNatureId")]
        public int? MasterOrderNatureId { get; set; }

    }
}
