using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{

    [Table(AppConsts.Tables.Customer, Schema = AppConsts.Schema.Dbo)]
    public class Customer
    {
        [Key]
        public Guid CustomerId { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        public short? PlateformType { get; set; }

        public short? SubjectTva { get; set; }

        public Guid? EstablishmentId { get; set; }

        [StringLength(50)]
        public string CrossdeskIPDatabase { get; set; }

        public short? BillingCarrierWeight { get; set; }

        [StringLength(20)]
        public string Code { get; set; }

        public Guid? CustomerInvoiceParameterId { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? FinderFeeAmount { get; set; }

        public short? Type { get; set; }

        [StringLength(70)]
        public string RelationshipMailReply { get; set; }

        [StringLength(50)]
        public string RelationshipMailSenderName { get; set; }

        [StringLength(255)]
        public string RelationshipMailCopy { get; set; }

        [StringLength(10)]
        public string RelationshipSmsSender { get; set; }

        [StringLength(25)]
        public string? ReportUser { get; set; }

        public DateTime? CreatedDate { get; set; }

        public short? Billable { get; set; }

        [Required]
        public int Active { get; set; }

        public short? CollectBagCount { get; set; }

        public short? CollectType { get; set; }

        public Guid? CarrierAccountRoutingAggregateId { get; set; }

        public short? CarrierDeclaration { get; set; }

        public Guid? CarrierAccountRoutingGroupAggregateId { get; set; }

        public short? AnonymizeDelay { get; set; }

        [StringLength(3)]
        public string? MasterCode { get; set; }

        [StringLength(35)]
        public string? CarrierCommercialName { get; set; }
    }

}
