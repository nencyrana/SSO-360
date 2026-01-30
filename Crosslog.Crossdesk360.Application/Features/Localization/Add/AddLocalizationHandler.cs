using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Add
{
    public class AddLocalizationHandler(ILocalizationService localizationService,IHelperService helperService,
        ILogger<AddLocalizationHandler> logger,
        IMessageService messageService) : IRequestHandler<AddLocalizationCommand, Result>
    {
        public async Task<Result> Handle(AddLocalizationCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int? result = await localizationService.AddLocalizationAsync(command, cancellationToken);
                return result != null ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.LocalizationAdded), data: result) :
                    Result.Failure(await messageService.GetErrorMessage(ClientErrors.LocalizationAlreadyExists));

            }, logger);
        }
    }
}
