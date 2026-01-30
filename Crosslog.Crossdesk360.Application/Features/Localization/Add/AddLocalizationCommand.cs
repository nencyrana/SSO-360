using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Add
{
    public class AddLocalizationCommand : IRequest<Result>
    {
        public string Code { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }
        public List<LocalizationInput> Translations { get; set; }
    }

    public class LocalizationInput
    {
        public int LanguageId { get; set; }
        public string Text { get; set; }
    }
}
