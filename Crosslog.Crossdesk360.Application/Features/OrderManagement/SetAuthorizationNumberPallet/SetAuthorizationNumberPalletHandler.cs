using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetAuthorizationNumberPallet
{
    public class SetAuthorizationNumberPalletHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<SetAuthorizationNumberPalletHandler> logger)
            : IRequestHandler<SetAuthorizationNumberPalletCommand, Result>
    {
        public async Task<Result> Handle(SetAuthorizationNumberPalletCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.SetAuthorizationNumberPalletAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
