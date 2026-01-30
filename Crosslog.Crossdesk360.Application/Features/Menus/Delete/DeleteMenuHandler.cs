using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Delete
{
    public class DeleteMenuHandler(IMenuService menuService, IMessageService messageService, ILogger<DeleteMenuHandler> logger, IHelperService helperService) : IRequestHandler<DeleteMenuCommand, Result>
    {
        public async Task<Result> Handle(DeleteMenuCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await menuService.DeleteMenuAsync(command, cancellationToken);
                return result ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.MenuDeleted), data: result) : Result.Failure(await messageService.GetErrorMessage(ClientErrors.UnableDeleteMenu));
            }, logger);
        }
    }
}
