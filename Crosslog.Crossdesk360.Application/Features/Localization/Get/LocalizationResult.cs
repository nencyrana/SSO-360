namespace Crosslog.Crossdesk360.Application.Features.Localization.Get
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
