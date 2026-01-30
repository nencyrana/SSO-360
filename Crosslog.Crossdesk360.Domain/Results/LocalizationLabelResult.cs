using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class LocalizationLabelResult
    {
        public int LocalizationLabelId { get; set; }
        public string Code { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }

        public List<LocalizationResult> Localization { get; set; }
    }

    public class LocalizationResult
    {
        public int LocalizationLabelId { get; set; }
        public int LanguageId { get; set; }
        public string LanguageName { get; set; }
        public string Text { get; set; }
        public string LanguageCode { get; set; }
    }
}
