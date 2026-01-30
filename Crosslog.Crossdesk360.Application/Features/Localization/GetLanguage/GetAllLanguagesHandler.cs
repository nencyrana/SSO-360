using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.GetLanguage
{
    public class GetAllLanguagesHandler(ILocalizationService localizationService,IHelperService helperService ,ILogger<GetAllLanguagesHandler> logger) : IRequestHandler<GetAllLanguagesQuery, Result>
    {
        public async Task<Result> Handle(GetAllLanguagesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<LanguageResult> result = await localizationService.GetLanguageAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
