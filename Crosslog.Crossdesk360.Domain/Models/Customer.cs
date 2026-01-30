using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Customer)]
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public int WarehouseId { get; set; } = 0;

        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Database { get; set; }

        public int? IsActive { get; set; }

        [MaxLength(36)]
        public string? Guid { get; set; }

        public int? DbServerId { get; set; }

        [MaxLength(20)]
        public string? ClusterId { get; set; }

        [MaxLength(255)]
        public string? MailSysAdmin { get; set; }

        [MaxLength(8000)]
        public string? CustomerMailCc { get; set; }

        [MaxLength(500)]
        public string? CustomerMail { get; set; }

        public int QuantityMovement { get; set; } = 0;

        [MaxLength(20)]
        public string? ShipmentUser { get; set; }

        [MaxLength(20)]
        public string? ShipmentPassword { get; set; }

        public int Type { get; set; } = 0;

        [MaxLength(25)]
        public string? ReportUser { get; set; }

        public int TaxRateId { get; set; } = 5;

        [MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public int ParameterType { get; set; } = 0;

        [MaxLength(50)]
        public string? ForwarderName { get; set; }

        [MaxLength(500)]
        public string? HtmlAssistance { get; set; }

        public string? Comment { get; set; }

        public int InterfaceType { get; set; } = 0;

        public int Monitoring { get; set; } = 1;

        public int Analysing { get; set; } = 1;

        public short? UsePrimiweb { get; set; } = 0;

        public short? UseService { get; set; } = 0;

        public short? UseCms { get; set; } = 0;

        public short? UseFiles { get; set; } = 0;

        public DateTime? FinalDepartureDate { get; set; }

        [MaxLength(70)]
        public string? RelationshipMailReply { get; set; }

        [MaxLength(50)]
        public string? RelationshipMailSenderName { get; set; }

        [MaxLength(255)]
        public string? RelationshipMailCopy { get; set; }

        [MaxLength(10)]
        public string? RelationshipSmsSender { get; set; }

        public short TrackingVersion { get; set; } = 1;

        public short? Test { get; set; } = 0;

        public ICollection<AuthenticationUserCustomer> AuthenticationUserCustomers { get; set; }
        public ICollection<CustomerGroupCustomer> CustomerGroupCustomers { get; set; }
    }

}
