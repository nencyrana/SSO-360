using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Get
{
    public class GetAllLocalizationsHandler(ILocalizationService localizationService,IHelperService helperService, ILogger<GetAllLocalizationsHandler> logger) : IRequestHandler<GetAllLocalizationsQuery, Result>
    {
        public async Task<Result> Handle(GetAllLocalizationsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<Domain.Results.LocalizationLabelResult> result = await localizationService.GetLocalizationCacheAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
