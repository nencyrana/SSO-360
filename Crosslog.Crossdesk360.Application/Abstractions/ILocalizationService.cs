using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Abstractions
{
    public interface ILocalizationService
    {
        Task<List<LocalizationLabelResult>> GetLocalizationAsync(CancellationToken cancellationToken = default);
        Task<List<LanguageResult>> GetLanguageAsync(CancellationToken cancellationToken = default);
        Task<int?> AddLocalizationAsync(AddLocalizationCommand command, CancellationToken cancellationToken = default);
        Task<LocalizationLabelResult?> GetLocalizationByIdAsync(int localizationLabelId, CancellationToken cancellationToken = default);
        Task<bool> UpdateLocalizationAsync(UpdateLocalizationCommand command, CancellationToken cancellationToken = default);
        Task<bool> DeleteLocalizationAsync(int localizationLabelId, CancellationToken cancellationToken = default);
        Task<List<LocalizationLabelResult>> GetLocalizationCacheAsync(CancellationToken cancellationToken = default);
        Task<List<LanguageResult>> GetLanguagesCacheAsync(CancellationToken cancellationToken = default);
        Task<String> GetLocalizationLabelValueAsync(string code, CancellationToken cancellationToken=default);

        //Task<List<LocalizationLabelResult>> GetLocalizationAsync(CancellationToken cancellationToken = default);
        //Task<List<LocalizationLabelResult>> GetLocalizationCacheAsync(CancellationToken cancellationToken = default);
        //List<LocalizationLabelResult> GetLocalizationCache(CancellationToken cancellationToken = default);
    }
}
