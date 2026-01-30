using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControlePesee.ProduitAnomalie
{
    public class ProduitAnomalieHandler(
     IOrderBoxService orderBoxService,
     IHelperService helperService,
     ILogger<ProduitAnomalieHandler> logger,
     IUserContext userContext,
     IGlobalCustomerService globalCustomerService,
     ICustomExceptionService customExceptionService)
     : IRequestHandler<ProduitAnomalieCommand, Result>
    {
        public async Task<Result> Handle(ProduitAnomalieCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string login = await globalCustomerService.GetCurrentUserLoginAsync(cancellationToken);
                await orderBoxService.UpdateBoxControlStateAsync(command.OrderNumber, userContext.CustomerId, command.BoxNumber, command.ControlState, login, cancellationToken);
                throw await customExceptionService.ThrowCustomExceptionAsync(ClientErrors.PlaceTrayInAnomalyPosition, cancellationToken);
            }, logger);
        }
    }
}
