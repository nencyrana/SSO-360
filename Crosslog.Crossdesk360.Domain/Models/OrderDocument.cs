using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.OrderDocument)]
    public class OrderDocument
    {
        [Key]
        public int OrderDocumentId { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [MaxLength(20)]
        public string OrderNumber { get; set; }

        public int? TemporaryPackId { get; set; }

        [Required]
        [MaxLength(30)]
        public string DocumentType { get; set; }

        [Required]
        [StringLength(36)]
        public string DocumentId { get; set; }

        public int Copies { get; set; } = 1;

        public bool DocumentPrinted { get; set; }

        public bool TransmittedToCarrier { get; set; }

        [NotMapped]
        public bool IsDeleted { get; set; }
    }

}
