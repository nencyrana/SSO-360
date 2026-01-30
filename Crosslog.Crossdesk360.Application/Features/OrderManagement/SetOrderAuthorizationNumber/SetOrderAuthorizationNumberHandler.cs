using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderAuthorizationNumber
{
    public class SetOrderAuthorizationNumberHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<SetOrderAuthorizationNumberHandler> logger)
            : IRequestHandler<SetOrderAuthorizationNumberCommand, Result>
    {
        public async Task<Result> Handle(SetOrderAuthorizationNumberCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.SetOrderAuthorizationNumberAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
