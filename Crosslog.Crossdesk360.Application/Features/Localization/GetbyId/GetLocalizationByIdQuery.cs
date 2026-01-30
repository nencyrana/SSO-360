using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Localization.GetbyId
{
    public class GetLocalizationByIdQuery : IRequest<Result>
    {
        public int LocalizationLabelId { get; set; }
    }
}
