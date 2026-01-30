using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.HtmlEmailTemplate)]
    public class HtmlEmailTemplate
    {
        public int HtmlEmailTemplateId { get; set; }
        public int SubjectLocalizationLabelId { get; set; }
        public int BodyLocalizationLabelId { get; set; }

        [ForeignKey(nameof(SubjectLocalizationLabelId))]
        public LocalizationLabel SubjectLabel { get; set; }

        [ForeignKey(nameof(BodyLocalizationLabelId))]
        public LocalizationLabel BodyLabel { get; set; }
    }
}
