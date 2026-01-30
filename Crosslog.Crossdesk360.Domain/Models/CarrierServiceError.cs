using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.CarrierServiceError)]
    public class CarrierServiceError
    {
        [Key]
        [Column("CarrierServiceErrorId")]
        public int CarrierServiceErrorId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("CarrierServiceCode")]
        public string CarrierServiceCode { get; set; } 

        [Required]
        [MaxLength(20)]
        [Column("OrderNumber")]
        public string OrderNumber { get; set; }
    }
}
