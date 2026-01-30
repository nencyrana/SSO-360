using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Update
{
    public class UpdateLocalizationCommand : IRequest<Result>
    {
        public int LocalizationLabelId { get; set; }
        public string Code { get; set; }
        public List<LocalizationInput> Translations { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationName { get; set; }

    }
}
