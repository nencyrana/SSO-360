using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UnlockBlockingOrderDocumentInstruction
{
    public class UnlockBlockingOrderDocumentInstructionHandler(ILogger<UnlockBlockingOrderDocumentInstructionHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<UnlockBlockingOrderDocumentInstructionCommand, Result>
    {
        public async Task<Result> Handle(UnlockBlockingOrderDocumentInstructionCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UnlockBlockingOrderDocumentInstructionAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
