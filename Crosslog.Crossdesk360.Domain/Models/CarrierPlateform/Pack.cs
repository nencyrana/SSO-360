using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    [Table(AppConsts.Tables.Pack, Schema = AppConsts.Schema.Dbo)]
    public class Pack
    {
        [Key]
        public Guid PackId { get; set; }

        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public Guid CarrierServiceId { get; set; }

        [Required]
        public int PackCounter { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid DocumentId { get; set; }

        [Required]
        [MaxLength(30)]
        public string PackNumber { get; set; }

        public Guid? PackStateId { get; set; }

        [Required]
        [MaxLength(30)]
        public string TrackingNumber { get; set; }

        [Required]
        [Column(TypeName = "decimal(9,3)")]
        public decimal Weight { get; set; }

        [Column(TypeName = "decimal(9,3)")]
        public decimal? CarrierWeight { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Volume { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PackAmount { get; set; }

        [Required]
        public int OrderPackCount { get; set; }

        [Required]
        public int OrderPackNumber { get; set; }

        [Required]
        public short Declared { get; set; }

        public DateTime? DeclaredDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Width { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Height { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,5)")]
        public decimal Length { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CashOnDeliveryAmount { get; set; }

        [Required]
        public short Cancelled { get; set; }

        [Required]
        public short Synchronized { get; set; }

        [MaxLength(20)]
        public string? BillingTypeCode { get; set; }

        [Required]
        public short Billed { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [MaxLength(40)]
        public string? SecondaryTrackingNumber { get; set; }

        public DateTime? StartBearingDate { get; set; }
        public DateTime? FinishBearingDate { get; set; }
        public int? BearingDelay { get; set; }
        public DateTime? EstimatedDelay { get; set; }

        [MaxLength(15)]
        public string? PickupPointNumber { get; set; }

        [Required]
        public short DangerousGoods { get; set; }

        public Guid? CarrierServiceOptionId { get; set; }

        [MaxLength(15)]
        public string? AccountCode { get; set; }

        public short? Delayed { get; set; }

        [Required]
        public short BilledAdvanced { get; set; }

        [Required]
        public short DeclaredReal { get; set; }
    }

}
