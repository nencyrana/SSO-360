using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderToSendAsPartial
{
    public class SetOrderToSendAsPartialHandler(ILogger<SetOrderToSendAsPartialHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<SetOrderToSendAsPartialCommand, Result>
    {
        public async Task<Result> Handle(SetOrderToSendAsPartialCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.SetOrderToSendAsPartialAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}