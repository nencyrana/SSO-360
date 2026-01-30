using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.HouseAirWaybill)]
    public class HouseAirWaybill
    {
        [Key]
        [Column("HouseAirWaybillId")]
        public int HouseAirWaybillId { get; set; }

        [Column("MasterAirWaybillId")]
        public int? MasterAirWaybillId { get; set; }

        [Required]
        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [Column("AuthenticationUserId")]
        public int AuthenticationUserId { get; set; }

        [Required]
        [Column("Code")]
        [StringLength(11)]
        public string Code { get; set; }

        [Required]
        [Column("BookingNumber")]
        [StringLength(20)]
        public string BookingNumber { get; set; }

        [Required]
        [Column("AirlineId")]
        public int AirlineId { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Column("State")]
        public int State { get; set; } = 0;

        [Column("DocumentId")]
        [StringLength(36)]
        public string DocumentId { get; set; }

        [Column("Volume", TypeName = "decimal(8,2)")]
        public decimal? Volume { get; set; }

        [Column("Weight", TypeName = "decimal(8,2)")]
        public decimal? Weight { get; set; }

        [Column("ActualWeight", TypeName = "decimal(8,2)")]
        public decimal? ActualWeight { get; set; }

    }
}
