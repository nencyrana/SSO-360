using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UpdatePickupRequest
{
    public class UpdatePickupRequestHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<UpdatePickupRequestHandler> logger)
            : IRequestHandler<UpdatePickupRequestCommand, Result>
    {
        public async Task<Result> Handle(UpdatePickupRequestCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UpdatePickupRequestAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
