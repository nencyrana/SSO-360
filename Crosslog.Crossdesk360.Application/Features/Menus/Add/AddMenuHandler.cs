using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Menus.Add
{
    public class AddMenuHandler(IMenuService menuService, IMessageService messageService, ILogger<AddMenuHandler> logger, IHelperService helperService) : IRequestHandler<AddMenuCommand, Result>
    {
        public async Task<Result> Handle(AddMenuCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int? result = await menuService.AddMenuAsync(command, cancellationToken);
                return result != null ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.MenuAdded), data: result) :
                    Result.Failure(await messageService.GetErrorMessage(ClientErrors.MenuAlreadyExists));
            }, logger);
        }
    }
}
