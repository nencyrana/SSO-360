using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.MappingImport)]
    public class MappingImport
    {
        [Key]
        [Column("MappingImportId")]
        public int MappingImportId { get; set; }

        [Column("CustomerId")]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(25)]
        [Column("Name")]
        public string Name { get; set; }

        [Required]
        [MaxLength(3)]
        [Column("Separator")]
        public string Separator { get; set; }

        [Column("Default")]
        public int Default { get; set; }

        [Column("Type")]
        public int Type { get; set; }

        [Column("Internal")]
        public int Internal { get; set; }

        public virtual ICollection<MappingImportCarrier> MappingImportCarriers { get; set; } = new HashSet<MappingImportCarrier>();
        public virtual ICollection<MappingImportRetail> MappingImportRetails { get; set; } = new HashSet<MappingImportRetail>();
    }
}
