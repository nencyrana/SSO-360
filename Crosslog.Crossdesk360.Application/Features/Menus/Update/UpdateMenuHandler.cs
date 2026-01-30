using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Update
{
    public class UpdateMenuHandler(IMenuService menuService, IMessageService messageService, ILogger<UpdateMenuHandler> logger, IHelperService helperService) : IRequestHandler<UpdateMenuCommand, Result>
    {
        public async Task<Result> Handle(UpdateMenuCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await menuService.UpdateMenuAsync(command, cancellationToken);
                return result ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.MenuUpdated), data: result) : Result.Failure(await messageService.GetErrorMessage(ClientErrors.MenuAlreadyExists));
            }, logger);
        }
    }
}
