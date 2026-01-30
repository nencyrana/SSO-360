using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.GetbyId
{
    public class GetLocalizationByIdHandler(ILocalizationService localizationService,
        ILogger<GetLocalizationByIdHandler> logger,
        IHelperService helperService,
        IMessageService messageService) : IRequestHandler<GetLocalizationByIdQuery, Result>
    {
        public async Task<Result> Handle(GetLocalizationByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LocalizationLabelResult? result = await localizationService.GetLocalizationByIdAsync(query.LocalizationLabelId, cancellationToken);
                if (result == null) { return Result.Failure(await messageService.GetErrorMessage(ClientErrors.LanguageNotFound, cancellationToken)); }
                return Result.Success(result);
            }, logger);
        }
    }
}
