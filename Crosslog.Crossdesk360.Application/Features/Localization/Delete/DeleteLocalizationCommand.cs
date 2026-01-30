using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Delete
{
    public class DeleteLocalizationCommand : IRequest<Result>
    {
        public int LocalizationLabelId { get; set; }
    }
}
