using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentValidation;

namespace Crosslog.Crossdesk360.Application.Features.Localization.GetbyId
{
    public class GetLocalizationByIdQueryValidator : AbstractValidator<GetLocalizationByIdQuery>
    {
        public GetLocalizationByIdQueryValidator(IMessageService messageService)
        {
            RuleFor(x => x.LocalizationLabelId)
               .CustomAsync(async (labelId, context, cancellationToken) =>
               {
                   if (labelId == default(int))
                   {
                       string message = await messageService.GetLocalizedMessageAsync(
                           FluentValidationErrors.LocLabelIdRequired,
                           cancellationToken
                       );
                       context.AddFailure(message);
                   }
               });
        }
    }
}
