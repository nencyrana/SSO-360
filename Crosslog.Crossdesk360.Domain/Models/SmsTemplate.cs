using Crosslog.Crossdesk360.Domain.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace Crosslog.Crossdesk360.Domain.Models
{
    [Table(AppConsts.Tables.SmsTemplate)]
    public class SmsTemplate
    {
        public int SmsTemplateId { get; set; }
        public int BodyLocalizationLabelId { get; set; }

        [ForeignKey(nameof(BodyLocalizationLabelId))]
        public LocalizationLabel BodyLabel { get; set; }
    }
}
