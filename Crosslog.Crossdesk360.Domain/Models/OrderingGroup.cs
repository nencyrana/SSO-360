using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderingGroup)]
    public class OrderingGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderingGroupId { get; set; }

        [Required]
        public int GroupNumber { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [StringLength(70)]
        [Column(TypeName = "varchar")]
        public string ProductCode { get; set; }

        [StringLength(20)]
        [Column(TypeName = "varchar")]
        public string? ProductLotCode { get; set; }

        [StringLength(20)]
        [Column(TypeName = "varchar")]
        public string? ProductVariantCode { get; set; }

        [StringLength(60)]
        [Column(TypeName = "varchar")]
        public string BarCode { get; set; }

        [StringLength(30)]
        [Column(TypeName = "varchar")]
        public string ExternalCode { get; set; }

        [StringLength(60)]
        [Column(TypeName = "varchar")]
        public string? BarCodeInternal { get; set; }

        [Required]
        public int QuantityPicking { get; set; }

        [Required]
        public int QuantityReserve { get; set; }

        [Required]
        public int QuantityReserved { get; set; }

        [Required]
        public int QuantityRebut { get; set; }

        [Required]
        public int QuantityTransfert { get; set; }

        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string? Login { get; set; }

        [Required]
        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ArrivalTime { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReceiptTime { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? OrderedTime { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar")]
        public string? ArrivalLogin { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar")]
        public string ReceiptLogin { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar")]
        public string? OrderedLogin { get; set; }

        [Required]
        [StringLength(3)]
        [Column(TypeName = "varchar")]
        public string EventStock { get; set; }

        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string EventSource { get; set; }

        public int? SupplierArrivalRetailId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SupplierArrivalRetailDate { get; set; }

        [Required]
        public int ControlRequired { get; set; }

        [StringLength(6)]
        [Column(TypeName = "varchar")]
        public string? Sector { get; set; }

        public int? LocationIdSource { get; set; }
    }

}
