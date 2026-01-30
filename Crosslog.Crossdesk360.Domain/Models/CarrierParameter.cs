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
    [Table(AppConsts.Tables.CarrierParameter)]
    public class CarrierParameter
    {
        [Key]
        [Column("CarrierParametersId")]
        public int CarrierParametersId { get; set; }

        [Required]
        [Column("CarrierId")]
        public int CarrierId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [MaxLength(1)]
        [Column("CalculateWeightAutomatic")]
        public string? CalculateWeightAutomatic { get; set; }

        [Required]
        [MaxLength(1)]
        [Column("IsInsuranceCarrier")]
        public string IsInsuranceCarrier { get; set; } = "0";

        [Required]
        [Column("MinimumAmountInsurance")]
        [DataType(DataType.Currency)]
        public decimal MinimumAmountInsurance { get; set; } = 0.00M;

        [MaxLength(10)]
        [Column("CommunicationChannel")]
        public string? CommunicationChannel { get; set; }

        [MaxLength(10)]
        [Column("CustomerCarrierCode")]
        public string? CustomerCarrierCode { get; set; }

        [Required]
        [Column("DisplayRank")]
        public int DisplayRank { get; set; } = 0;

        [Required]
        [Column("Monitoring")]
        public int Monitoring { get; set; } = 1;

        // Navigation property (optional, assuming related Carrier entity exists)
        //[ForeignKey("CarrierId")]
        //public virtual Carrier? Carrier { get; set; }
    }
}
