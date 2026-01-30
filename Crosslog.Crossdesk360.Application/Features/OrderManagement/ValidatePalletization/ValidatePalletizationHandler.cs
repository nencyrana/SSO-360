using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.ValidatePalletization
{
    public class ValidatePalletizationHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<ValidatePalletizationHandler> logger)
            : IRequestHandler<ValidatePalletizationCommand, Result>
    {
        public async Task<Result> Handle(ValidatePalletizationCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.ValidatePalletizationAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }

}
