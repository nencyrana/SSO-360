#region Using Directives
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Localization.Add;
using Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage;
using Crosslog.Crossdesk360.Application.Features.Localization.Update;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Mapster;
using Mapsy;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class LocalizationService(ICrossAccessRepository repository,
        ICacheService cacheService,
        IUserContext userContext) : ILocalizationService
    {
        public async Task<List<LocalizationLabelResult>> GetLocalizationAsync(CancellationToken cancellationToken = default)
        {
            List<LocalizationLabelResult> localizations = await repository.GetQuery<LocalizationLabel>()
                              .Include(x => x.Applications)
                              .Include(x => x.Localization)
                              .ThenInclude(x => x.Language)
                              .Select(x => new LocalizationLabelResult
                              {
                                  LocalizationLabelId = x.LocalizationLabelId,
                                  Code = x.Code,
                                  ApplicationId = x.ApplicationId,
                                  ApplicationName = x.Applications.Name,
                                  Localization = x.Localization.Select(l => new LocalizationResult
                                  {
                                      LocalizationLabelId = l.LocalizationLabelId,
                                      LanguageId = l.LanguageId,
                                      Text = l.Text,
                                      LanguageName = l.Language.Name,
                                      LanguageCode = l.Language.Code
                                  }).ToList()
                              })
                              .OrderBy(x=>x.Code)
                              .ToListAsync(cancellationToken);

            return localizations;
        }

        public async Task<int?> AddLocalizationAsync(AddLocalizationCommand command, CancellationToken cancellationToken = default)
        {
            return await repository.ExecuteInTransactionAsync<int?>(async () =>
            {
                LocalizationLabel? existingLabel = await repository.GetQuery<LocalizationLabel>()
                                    .FirstOrDefaultAsync(x => x.Code == command.Code.Trim() && x.ApplicationId == command.ApplicationId, cancellationToken);

                if (existingLabel != null)
                {
                    return null;
                }

                var translationsToAdd = command.Translations
                                                .Select(t => new Localization
                                                {
                                                    LanguageId = t.LanguageId,
                                                    Text = t.Text.Trim()
                                                }).ToList();

                existingLabel = new LocalizationLabel
                {
                    Code = command.Code.Trim(),
                    ApplicationId = command.ApplicationId,
                    Localization = translationsToAdd,
                    CreatedAt = DateTime.Now,
                    CreatedBy = userContext.UserId
                };

                await repository.AddAsync(existingLabel, false, cancellationToken);
                await repository.SaveChangesAsync(cancellationToken);

                // Cache Update
                await RefreshLocalizationCacheAsync(cancellationToken);

                return existingLabel.LocalizationLabelId;
            }, cancellationToken);
        }

        public async Task<LocalizationLabelResult?> GetLocalizationByIdAsync(int localizationLabelId, CancellationToken cancellationToken = default)
        {
            LocalizationLabel? label = await repository.GetQuery<LocalizationLabel>()
                            .Include(x => x.Localization)
                            .FirstOrDefaultAsync(x => x.LocalizationLabelId == localizationLabelId, cancellationToken);
            //LocalizationLabelResult res = new LocalizationLabelResult
            //{
            //    ApplicationId = label.ApplicationId,
            //    ApplicationName = label.Applications.Name,
            //    Code = label.Code,
            //    LocalizationLabelId = label.LocalizationLabelId,
            //    Localization = label.Localization
            //    .Select(loc => new LocalizationResult
            //    {
            //        Text = loc.Text,
            //        LocalizationLabelId = loc.LocalizationLabelId,
            //        LanguageId = loc.LanguageId,

            return label?.Adapt<LocalizationLabelResult>();
        }

        public async Task<List<LanguageResult>> GetLanguageAsync(CancellationToken cancellationToken = default)
        {
            List<Language> languages = await repository.GetQuery<Language>()
                           .AsNoTracking()
                           .ToListAsync(cancellationToken);

            return languages.Adapt<List<LanguageResult>>();
        }

        public async Task<bool> UpdateLocalizationAsync(UpdateLocalizationCommand command, CancellationToken cancellationToken = default)
        {
            LocalizationLabel? existingLabel = await repository.GetQuery<LocalizationLabel>()
        .Include(x => x.Localization)
        .FirstOrDefaultAsync(x => x.LocalizationLabelId == command.LocalizationLabelId, cancellationToken);

            if (existingLabel == null)
                return false;
            //Check if the Code is present in the other application
            LocalizationLabel? existingCode = await repository.GetQuery<LocalizationLabel>()
               .FirstOrDefaultAsync(x => x.Code == command.Code && x.ApplicationId == command.ApplicationId && x.LocalizationLabelId != command.LocalizationLabelId, cancellationToken);

            if (existingCode != null)
            {
                return false;
            }

            existingLabel.ApplicationId = command.ApplicationId;
            existingLabel.ModifiedBy = userContext.UserId;
            existingLabel.ModifiedAt = DateTime.Now;

            // Get existing translations for the current label
            List<Localization> existingTranslations = existingLabel.Localization.ToList();

            // Prepare a list of new translations to add
            List<Localization> newTranslations = new List<Localization>();

            foreach (LocalizationInput translation in command.Translations)
            {
                // Find the existing translation for the given language
                Localization? existingTranslation = existingTranslations
                    .Find(t => t.LanguageId == translation.LanguageId);

                if (existingTranslation != null)
                {
                    // Update the existing translation text
                    existingTranslation.Text = translation.Text.Trim();
                    existingTranslation.ModifiedAt = DateTime.Now;
                    existingTranslation.ModifiedBy = userContext.UserId;
                    await repository.UpdateAsync(existingTranslation, cancellationToken: cancellationToken);
                }
                else
                {
                    // Add a new translation if one doesn't exist
                    Localization newTranslation = new Localization
                    {
                        LocalizationLabelId = existingLabel.LocalizationLabelId,
                        LanguageId = translation.LanguageId,
                        Text = translation.Text.Trim(),
                        CreatedAt = DateTime.Now,
                        CreatedBy = userContext.UserId
                    };
                    newTranslations.Add(newTranslation);
                }
            }

            // Perform all updates and adds in a single save operation
            await repository.UpdateAsync(existingLabel, false, cancellationToken);
            if (newTranslations.Count > 0) await repository.AddRangeAsync(newTranslations, false, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);

            //update cache
            await RefreshLocalizationCacheAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteLocalizationAsync(int localizationLabelId, CancellationToken cancellationToken = default)
        {
            // Fetch the localization label along with related localizations
            LocalizationLabel? localizationLabel = await repository.GetQuery<LocalizationLabel>()
                        .Include(x => x.Localization)
                        .FirstOrDefaultAsync(x => x.LocalizationLabelId == localizationLabelId, cancellationToken);

            if (localizationLabel == null)
                return false;

            await repository.RemoveRangeAsync<Localization>(localizationLabel.Localization, false, cancellationToken);
            // Remove the localization label
            await repository.DeleteAsync<LocalizationLabel>(localizationLabelId, false, cancellationToken);

            await repository.SaveChangesAsync(cancellationToken);

            // delete from cache
            await RefreshLocalizationCacheAsync(cancellationToken);

            return true;
        }

        public async Task<List<LocalizationLabelResult>> GetLocalizationCacheAsync(CancellationToken cancellationToken = default)
        {
            string key = AppConsts.CacheKeys.Localizations;
            List<LocalizationLabelResult>? cache = await cacheService
                            .GetOrDefaultAsync<List<LocalizationLabelResult>?>(key, token: cancellationToken);

            if (cache is null)
            {
                
                List<LocalizationLabelResult> localizations = await GetLocalizationAsync(cancellationToken);
                await RefreshLocalizationCacheAsync(cancellationToken);
                return localizations;
            }

            return cache;
        }
        
        public async Task<List<LanguageResult>> GetLanguagesCacheAsync(CancellationToken cancellationToken = default)
        {
            string key = AppConsts.CacheKeys.Languages;
            List<LanguageResult>? cache = await cacheService
                            .GetOrDefaultAsync<List<LanguageResult>?>(key, token: cancellationToken);

            if (cache is null)
            {
                List<LanguageResult> languages = await GetLanguageAsync(cancellationToken);
                await cacheService.SetAsync(key, languages, token: cancellationToken);
                await cacheService.UpdateVersionAsync(key, cancellationToken);
                return languages;
            }

            return cache;
        }

        private async Task RefreshLocalizationCacheAsync(CancellationToken cancellationToken)
        {
            var localizations = await GetLocalizationAsync(cancellationToken);
            await cacheService.SetAsync(AppConsts.CacheKeys.Localizations, localizations, token: cancellationToken);
            await cacheService.UpdateVersionAsync(AppConsts.CacheKeys.Localizations, cancellationToken);
        }
        public async Task<String> GetLocalizationLabelValueAsync(string code, CancellationToken cancellationToken)
        {
            List<LocalizationLabelResult> localizationLabelResults= await GetLocalizationCacheAsync(cancellationToken);
            LocalizationLabelResult? label = localizationLabelResults.Find(x => x.Code == code);
            string result = label?.Localization?.Find(x => x.LanguageCode == userContext.Language)?.Text ?? string.Empty;
            return result;
        }
    }
}
