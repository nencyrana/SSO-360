using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Order)]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public int IndexDelivery { get; set; }

        [Required]
        public int IndexBill { get; set; }

        [StringLength(20)]
        public string? CustomerNumber { get; set; } = string.Empty;

        [StringLength(1)]
        public char? Payment { get; set; } = '0';

        public string? MsgBusiness { get; set; }

        public string? MsgGift { get; set; }

        [StringLength(9)]
        public string? Company { get; set; }

        public DateTime? AppointmentDate { get; set; }

        public DateTime? AppointmentDateMax { get; set; }

        public DateTime? ModificationDate { get; set; }

        public DateTime? OrderDate { get; set; }

        [StringLength(20)]
        public string? OriginCode { get; set; }

        public TimeSpan? OrderTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalItems { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalItemsHT { get; set; } = 0.00m;

        [StringLength(10)]
        public string? OfferCode { get; set; }

        [Required]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal Discount { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal DiscountHT { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(4, 2)")]
        public decimal DiscountTaxRate { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalItemsDiscount { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalItemsDiscountHT { get; set; } = 0.00m;

        [StringLength(3)]
        public string? CarrierCode { get; set; }

        [StringLength(20)]
        public string? CarrierName { get; set; }

        [Required]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal ShipmentPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(8, 2)")]
        public decimal ShipmentPriceHT { get; set; }

        [Required]
        [Column(TypeName = "decimal(4, 2)")]
        public decimal ShipmentPriceTaxRate { get; set; }

        public int? CarrierTvaCode { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalOrder { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalOrderHT { get; set; }

        [StringLength(3)]
        public string? Currency { get; set; }

        [StringLength(1)]
        public char? GiftFlag { get; set; } = '0';

        [StringLength(3)]
        public string? VersionCode { get; set; }

        [StringLength(1)]
        public string? LockCode { get; set; }

        public int? CustomerBillNumber { get; set; }

        [Required]
        [StringLength(3)]
        public string StateCode { get; set; }

        public string? Comment { get; set; }

        [StringLength(30)]
        public string? Service1 { get; set; }

        [StringLength(20)]
        public string? Service2 { get; set; }

        [StringLength(20)]
        public string? Service3 { get; set; }

        [StringLength(1)]
        public char? BillType { get; set; } = '0';

        [StringLength(9)]
        public string? BrandCode { get; set; }

        [StringLength(2)]
        public string? Language { get; set; } = "FR";

        public decimal? Gauge { get; set; }

        [StringLength(1)]
        public char? OrderNature { get; set; } = '0';

        [Column(TypeName = "decimal(8, 2)")]
        public decimal? CodAmount { get; set; } = 0.00m;

        [StringLength(2)]
        public string? DiscountTvaCode { get; set; } = "7";

        [StringLength(50)]
        public string? ExternalNumber { get; set; } = string.Empty;

        [StringLength(3)]
        [Required]
        public string WarehouseCode { get; set; } = string.Empty;

        [StringLength(20)]
        [Required]
        public string OrderNumberMother { get; set; } = string.Empty;

        [StringLength(1)]
        [Required]
        public char BillPrint { get; set; } = '0';

        public DateTime? BillPrintDate { get; set; }

        [StringLength(10)]
        public string? RecipientAddressType { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        public decimal? TotalWeee { get; set; } = 0.00m;

        [StringLength(1)]
        public char? FlagCustomsTaxFranc { get; set; } = '0';

        [Required]
        public int NbProductReferences { get; set; } = 1;

        [Required]
        [StringLength(1)]
        public string FlagPreparing { get; set; } = "0";

        [Required]
        [StringLength(50)]
        public string ServiceCode { get; set; } = string.Empty;

        [StringLength(10)]
        public string? ShippingBillTypeCode { get; set; }

        [Required]
        public int SplitTypeCode { get; set; } = 0;

        [StringLength(10)]
        public string? EdiNumber { get; set; }

        [StringLength(3)]
        public string? PaymentStatus { get; set; }

        public int? NbPayments { get; set; }

        [StringLength(3)]
        public string? GaugeUnit { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        public decimal? Capacity { get; set; }

        [StringLength(3)]
        public string? CapacityUnit { get; set; }

        [StringLength(25)]
        public string? ShippingGroupId { get; set; } = "0";

        [StringLength(20)]
        public string? LogisticSplitParentNumber { get; set; }

        public string? DirectivesMessage { get; set; }

        public DateTime? CompleteDate { get; set; }

        public DateTime? LaunchDate { get; set; }

        public DateTime? PickingDate { get; set; }

        public DateTime? SortDate { get; set; }

        public DateTime? PackDate { get; set; }

        public DateTime? EndPackDate { get; set; }

        public DateTime? SortShipmentDate { get; set; }

        public DateTime? ShipmentDate { get; set; }

        public DateTime? DeliveryDate { get; set; }

        [Required]
        public int SortShipmentBlock { get; set; } = 0;

        public int? OrderGroupId { get; set; }

        [Required]
        public short Billed { get; set; } = 0;

        [Column(TypeName = "decimal(8, 2)")]
        public decimal? InsuranceValue { get; set; } = 0.00m;

        [Required]
        public short DocumentPrinted { get; set; } = 0;

        [Required]
        public int PackagingInstructionId { get; set; } = 0;

        [Required]
        public int GiftPackagingInstructionId { get; set; } = 0;

        [Required]
        public int GiftPackType { get; set; } = 0;

        [StringLength(10)]
        public string? PickupPointPassword { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int AuthenticationUserId { get; set; }

        [Required]
        public int DangerousGoods { get; set; } = 0;

        [Required]
        public int Priority { get; set; } = 0;

        [StringLength(2)]
        public string? CarrierOptionCode { get; set; }

        public int? IsParentOnLogisticSplit { get; set; }

        public int? MonitorState { get; set; }

        [Required]
        public short CarrierCustomer { get; set; } = 0;

        public DateTime? PreparationDate { get; set; }

        public DateTime? EstimatedDelay { get; set; }

        [Required]
        public short PlanningBlocked { get; set; } = 0;

        public DateTime? RunLogisticDate { get; set; } = DateTime.Now;

        public short? RunLogisticPriority { get; set; } = 0;

        [Required]
        public byte PartialExpeditionBlocking { get; set; } = 0;

        [Required]
        public byte InstructionDocumentsBlocking { get; set; } = 0;

        public int? OrderGroupingId { get; set; }

        [StringLength(20)]
        public string? AuthorizationNumber { get; set; }

        [Required]
        public short IsPickupRequest { get; set; } = 1;

        [Required]
        public short UploadPackDocumentType { get; set; } = 0;

        public DateTime? UnlockInstructionDocDate { get; set; }

        [StringLength(25)]
        public string? UnlockInstructionDocLogin { get; set; }

        public DateTime? ProcessingInstructionDocDate { get; set; }

        [StringLength(25)]
        public string? ProcessingInstructionDocLogin { get; set; }

        [StringLength(10)]
        public string? SaleCode { get; set; }
        [ForeignKey(nameof(OrderGroupingId))]
        public  OrderGrouping? OrderGrouping { get; set; }
        [ForeignKey(nameof(AuthenticationUserId))]
        public AuthenticationUser AuthenticationUser { get; set; }
    }




}
