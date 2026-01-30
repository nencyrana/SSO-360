using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction
{
    public class CancelOrderOnBlockingInstructionHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<CancelOrderOnBlockingInstructionHandler> logger)
            : IRequestHandler<CancelOrderOnBlockingInstructionCommand, Result>
    {
        public async Task<Result> Handle(CancelOrderOnBlockingInstructionCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await orderManagementService.CancelOrderOnBlockingInstructionAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
