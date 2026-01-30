using System.ComponentModel.DataAnnotations;

namespace Crosslog.Crossdesk360.Domain.Models.CarrierPlateform
{
    public class Brand
    {
        [Key]
        public Guid BrandId { get; set; }
        public Guid EstablishmentId { get; set; }
        public Guid? CustomerId { get; set; }
        public Guid EstablishmentBackId { get; set; }
        public Guid? CarrierAccountRoutingAggregateId { get; set; }
        public Guid? CarrierAccountRoutingGroupAggregateId { get; set; }
        public short MailNotification { get; set; }
        public short SmsNotification { get; set; }
        public short DeclarationAuto { get; set; }
        [MaxLength(10)]
        public required string Code { get; set; }
        [MaxLength(35)]
        public string? CarrierCommercialName { get; set; }
        [MaxLength(10)]
        public string? SmsSenderName { get; set; }
        [MaxLength(50)]
        public string? BrandCompanyName { get; set; }
        public int Active { get; set; }
    }
}
