using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UngroupOrder
{
    public class UngroupOrderHandler(ILogger<UngroupOrderHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<UngroupOrderCommand, Result>
    {
        public async Task<Result> Handle(UngroupOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UngroupOrderAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
