using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentValidation;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Update
{
    public class UpdateLocalizationCommandValidator : AbstractValidator<UpdateLocalizationCommand>
    {
        public UpdateLocalizationCommandValidator(IMessageService messageService)
        {
            RuleFor(x => x.Code)
              .CustomAsync(async (code, context, cancellationToken) =>
              {
                  if (string.IsNullOrEmpty(code))
                  {
                      string message = await messageService.GetLocalizedMessageAsync(
                          FluentValidationErrors.LocLabelCodeRequired,
                          cancellationToken
                      );
                      context.AddFailure(message);
                  }
              });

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

            RuleFor(x => x.Translations)
               .CustomAsync(async (translations, context, cancellationToken) =>
               {
                   if (translations == null || !translations.Any())
                   {
                       string message = await messageService.GetLocalizedMessageAsync(
                           FluentValidationErrors.TranslationRequired,
                           cancellationToken
                       );
                       context.AddFailure(message);
                   }
               });
        }
    }
}
