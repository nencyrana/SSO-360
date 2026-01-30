using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.Localization)]
    public class Localization : BaseEntity
    {
        [Key]
        public int LocalizationId { get; set; }
        public int LocalizationLabelId { get; set; }
        public int LanguageId { get; set; }
        public string Text { get; set; }

        [ForeignKey(nameof(LocalizationLabelId))]
        public LocalizationLabel LocalizationLabel { get; set; }
        [ForeignKey(nameof(LanguageId))]
        public Language Language { get; set; }
    }
}
