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
    [Table(AppConsts.Tables.OrderReturnEvent)]
    public class OrderReturnEvent
    {
        [Key]
        [Column("OrderReturnEventId")]
        public int OrderReturnEventId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [Column("OrderReturnId")]
        public int OrderReturnId { get; set; }

        [Required]
        [StringLength(2)]
        [Column("Code")]
        public string Code { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [StringLength(25)]
        [Column("CreatedLogin")]
        public string CreatedLogin { get; set; }

        [Required]
        [StringLength(3)]
        [Column("State")]
        public string State { get; set; }

        [StringLength(150)]
        [Column("Comment")]
        public string Comment { get; set; }

        [Required]
        [Column("Synchronized")]
        public int Synchronized { get; set; }

        [ForeignKey("OrderReturnId")]
        public virtual OrderReturn OrderReturn { get; set; }
    }
}
