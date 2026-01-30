using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.Delete
{
    public class DeleteLocalizationHandler(ILocalizationService localizationService,IHelperService helperService,
        ILogger<DeleteLocalizationHandler> logger,
        IMessageService messageService) : IRequestHandler<DeleteLocalizationCommand, Result>
    {
        public async Task<Result> Handle(DeleteLocalizationCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await localizationService.DeleteLocalizationAsync(command.LocalizationLabelId, cancellationToken);
                return Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.LocalizationDeleted));
            },logger);  
        }
    }
}
