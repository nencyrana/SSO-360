using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.MasterAirWayBill)]
    public class MasterAirWayBill
    {
        [Key]
        [Column("MasterAirWayBillId")]
        public int MasterAirWayBillId { get; set; }

        [Required]
        [Column("WarehouseId")]
        public int WarehouseId { get; set; }

        [Required]
        [Column("Code")]
        [StringLength(11)]
        public string Code { get; set; }

        [Required]
        [Column("AirlineId")]
        public int AirlineId { get; set; }

        [Required]
        [Column("DepartureAirportId")]
        public int DepartureAirportId { get; set; }

        [Required]
        [Column("ArrivalAirportId")]
        public int ArrivalAirportId { get; set; }

        [Required]
        [Column("EstimatedDepartureDate")]
        public DateTime EstimatedDepartureDate { get; set; }

        [Required]
        [Column("EstimatedArrivalDate")]
        public DateTime EstimatedArrivalDate { get; set; }

        [Column("DepartureDate")]
        public DateTime? DepartureDate { get; set; }

        [Column("ArrivalDate")]
        public DateTime? ArrivalDate { get; set; }

        [Required]
        [Column("FlightNumber")]
        [StringLength(20)]
        public string FlightNumber { get; set; }

        [Required]
        [Column("TotalWeight", TypeName = "decimal(8,2)")]
        public decimal TotalWeight { get; set; }

        [Required]
        [Column("State")]
        public int State { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Column("AuthenticationUserId")]
        public int AuthenticationUserId { get; set; }

        [Column("DocumentId")]
        [StringLength(36)]
        public string DocumentId { get; set; }

        [Column("OriginForwarder")]
        [StringLength(40)]
        public string OriginForwarder { get; set; }
    }
}
