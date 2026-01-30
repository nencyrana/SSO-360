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

    [Table(AppConsts.Tables.Pack)]
    public class Pack
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PackId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int CarrierId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int PackStateId { get; set; }

        [Required]
        [StringLength(30)]
        public string PackNumber { get; set; }

        [Required]
        [StringLength(40)]
        public string TrackingNumber { get; set; }

        [StringLength(40)]
        public string? TrackingNumberReturn { get; set; }

        [Required]
        [StringLength(20)]
        public string OrderNumber { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal WeightEstablished { get; set; }

        [StringLength(20)]
        public string? Class { get; set; }

        [Required]
        [StringLength(6)]
        public string PackStateCodeExternal { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? CalculatedWeight { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? InsuranceValue { get; set; }

        [Required]
        public DateTime UpdatedDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public TimeSpan CreatedHour { get; set; }

        [StringLength(20)]
        public string? PackageInformation1 { get; set; }

        [StringLength(20)]
        public string? PackageInformation2 { get; set; }

        [StringLength(20)]
        public string? PackageInformation3 { get; set; }

        [StringLength(3)]
        public string? CarrierCode { get; set; }

        [StringLength(20)]
        public string? Login { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Volume { get; set; }

        [Required]
        public int PackageTypeCode { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal CarrierWeight { get; set; }

        [StringLength(3)]
        public string? WeightUnit { get; set; }

        [StringLength(20)]
        public string? BoxNumber { get; set; }

        [StringLength(3)]
        public string? VolumeUnit { get; set; }

        public int? PackageTypeId { get; set; }

        public int? MasterPackId { get; set; }

        [Required]
        public int TemporaryPackId { get; set; }

        [Required]
        [StringLength(36)]
        public string ParcelId { get; set; }

        [StringLength(20)]
        public string? FinishPackLogin { get; set; }

        [StringLength(20)]
        public string? SortingLogin { get; set; }

        public DateTime? SortingTime { get; set; }

        public DateTime? FinishPackTime { get; set; }

        public int? TruckId { get; set; }

        [StringLength(20)]
        public string? ExternalPackId { get; set; }

        [StringLength(50)]
        public string? ParcelBarCode { get; set; }

        [Required]
        public int BurstGlobalId { get; set; }

        public DateTime? DeclaredDate { get; set; }

        public int? HouseAirWaybillId { get; set; }

        public int? CustomsState { get; set; }

        [Required]
        public int GenerateTime { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? WeightEntered { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? WeightVolume { get; set; }

        [Column(TypeName = "decimal(9,3)")]
        public decimal? WeightTransmittedToCarrier { get; set; }

        // Foreign Key Constraint for HouseAirWaybillId
        //[ForeignKey("HouseAirWaybillId")]
        //public virtual HouseAirWaybill? HouseAirWaybill { get; set; }

        // Navigation properties for other potential foreign keys
        //[ForeignKey("CustomerId")]
        //public virtual Customer Customer { get; set; }

        [ForeignKey("OrderId")]
        [NotMapped]
        public virtual Order Order { get; set; }

        //[ForeignKey("CarrierId")]
        //public virtual Carrier Carrier { get; set; }
    }
}
