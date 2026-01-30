#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class MessageService(ILocalizationService localizationService, IUserContext userContext) : IMessageService
    {
        public async Task<Error> GetErrorMessage(Error error, CancellationToken cancellationToken = default)
        {
            string localizationText = await GetLocalizationTextAsync(AppConsts.CacheKeys.ClientError(error.Code), cancellationToken);
            if (!string.IsNullOrEmpty(localizationText))
            {
                return new Error(error.Code, localizationText, error.Status);
            }
            return error;
        }
        public async Task<string> GetLocalizedMessageAsync(MessageResult messageResult, CancellationToken cancellationToken)
        {
            string localizationText = await GetLocalizationTextAsync(messageResult.Code, cancellationToken);
            if (!string.IsNullOrEmpty(localizationText))
            {
                return localizationText;
            }
            return messageResult.Description;
        }
        public async Task<Error> NotFoundAsync(string fieldName, CancellationToken ctx)
        {
            var errorMessage = await GetErrorMessage(ClientErrors.NotFound, ctx);
            errorMessage = errorMessage with
            {
                Description = errorMessage.Description.Replace("{name}", fieldName, StringComparison.InvariantCulture)
            };

            return errorMessage;
        }
        private async Task<string> GetLocalizationTextAsync(string key, CancellationToken cancellationToken)
        {
            string language = userContext.Language;
            List<Domain.Results.LocalizationLabelResult> localizations = await localizationService.GetLocalizationCacheAsync(cancellationToken);
            var label = localizations.FirstOrDefault(l => l.Code == key);
            string? text = label?.Localization.FirstOrDefault(t => t.LanguageCode == language)?.Text;

            return text ?? string.Empty;
        }
    }
}
