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
    [Table(AppConsts.Tables.CarrierDelay)]
    public class CarrierDelay
    {
        [Key]
        [Column("CarrierDelayId")]
        public int CarrierDelayId { get; set; }

        [Required]
        [Column("CarrierId")]
        public int CarrierId { get; set; }

        [Required]
        [Column("CountryId")]
        public int CountryId { get; set; }

        [Required]
        [Column("DeliveryDelay")]
        public int DeliveryDelay { get; set; }

        //// Navigation properties (optional, assuming related entities exist)
        //[ForeignKey("CarrierId")]
        //public virtual Carrier? Carrier { get; set; }

        //[ForeignKey("CountryId")]
        //public virtual Country? Country { get; set; }
    }
}
