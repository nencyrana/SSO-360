using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.LocalizationLabel)]
    public class LocalizationLabel : BaseEntity
    {
        [Key]
        public int LocalizationLabelId { get; set; }
        public string Code { get; set; }
        public int ApplicationId { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public Application Applications { get; set; }
        public ICollection<Menu> Menus { get; set; }
        public ICollection<Localization> Localization { get; set; }
        public ICollection<SmsTemplate> SmsTemplates { get; set; }
        public ICollection<HtmlEmailTemplate> EmailSubject { get; set; }
        public ICollection<HtmlEmailTemplate> EmailBody { get; set; }
    }
}
