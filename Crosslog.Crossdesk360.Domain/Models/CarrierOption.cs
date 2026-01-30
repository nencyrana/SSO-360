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
    [Table(AppConsts.Tables.CarrierOption)]
    public class CarrierOption
    {
        [Key]
        [Column("CarrierOptionId")]
        public int CarrierOptionId { get; set; }

        [Required]
        [Column("CarrierId")]
        public int CarrierId { get; set; }

        [Required]
        [MaxLength(2)]
        [Column("Code")]
        public string Code { get; set; } 

        [Required]
        [MaxLength(50)]
        [Column("Name")]
        public string Name { get; set; } 

        // Navigation property (optional, assuming related Carrier entity exists)
        //[ForeignKey("CarrierId")]
        //public virtual Carrier? Carrier { get; set; }
    }
}
