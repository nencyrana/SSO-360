using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Customer)]
    public class CarrierPlateformCustomer
    {
        [Key]
        public Guid CustomerId { get; set; }
        public string Name { get; set; } = null!;
        public short PlateformType { get; set; }
        public short SubjectTva { get; set; }
        public Guid? EstablishmentId { get; set; }
        public string? CrossdeskIPDatabase { get; set; }
        public short BillingCarrierWeight { get; set; }
        public string? Code { get; set; }
        public Guid? CustomerInvoiceParameterId { get; set; }
        public decimal FinderFeeAmount { get; set; }
        public short Type { get; set; }
        public string? RelationshipMailReply { get; set; }
        public string? RelationshipMailSenderName { get; set; }
        public string? RelationshipMailCopy { get; set; }
        public string? RelationshipSmsSender { get; set; }
        public string? ReportUser { get; set; }
        public DateTime CreatedDate { get; set; }
        public short Billable { get; set; }
        public int Active { get; set; }
        public short CollectBagCount { get; set; }
        public short CollectType { get; set; }
        public Guid? CarrierAccountRoutingAggregatedId { get; set; }
        public short CarrierDeclaration { get; set; }
        public Guid? CarrierAccountRoutingGroupAggregated { get; set; }
        public short AnonymizeDelay { get; set; }
        public string? MasterCode { get; set; }
        public string? CarrierCommercialName { get; set; }
    }

}
