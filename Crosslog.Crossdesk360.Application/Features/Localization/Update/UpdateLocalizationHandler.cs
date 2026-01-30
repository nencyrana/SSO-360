using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Update
{
    public class UpdateLocalizationHandler(ILocalizationService localizationService,IHelperService helperService,
        ILogger<UpdateLocalizationHandler> logger,
        IMessageService messageService) : IRequestHandler<UpdateLocalizationCommand, Result>
    {
        public async Task<Result> Handle(UpdateLocalizationCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await localizationService.UpdateLocalizationAsync(command, cancellationToken);
                if (result) return Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.LocalizationUpdated));
                else return Result.Failure(await messageService.GetErrorMessage(ClientErrors.KeyAlreadyExists));

            }, logger);
        }
    }
}
