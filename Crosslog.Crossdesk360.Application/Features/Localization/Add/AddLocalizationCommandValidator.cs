using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Shared;
using FluentValidation;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Add
{
    public class AddLocalizationCommandValidator : AbstractValidator<AddLocalizationCommand>
    {
        public AddLocalizationCommandValidator(IMessageService messageService)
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

            RuleFor(x => x.ApplicationId)
                .CustomAsync(async (appId, context, cancellationToken) =>
                {
                    if (appId == null || appId == default)
                    {
                        string message = await messageService.GetLocalizedMessageAsync(
                            FluentValidationErrors.ApplicationIdRequired,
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
