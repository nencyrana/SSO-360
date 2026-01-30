using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models.CrossDocument
{
    [Table(AppConsts.Tables.Document, Schema = AppConsts.Schema.Dbo)]
    public class Document
    {
        [Key]
        public Guid DocumentId { get; set; }

        [Required]
        public Guid DocumentTypeId { get; set; }

        public Guid? DocumentFormatId { get; set; }

        [Required]
        public byte[] Content { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public bool IsTemporary { get; set; }

        [MaxLength(255)]
        public string? Subject { get; set; }
    }
}
