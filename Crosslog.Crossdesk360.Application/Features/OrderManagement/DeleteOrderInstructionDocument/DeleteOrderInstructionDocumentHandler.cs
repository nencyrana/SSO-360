using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocument
{
    public class DeleteOrderInstructionDocumentHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<DeleteOrderInstructionDocumentHandler> logger)
            : IRequestHandler<DeleteOrderInstructionDocumentCommand, Result>
    {
        public async Task<Result> Handle(DeleteOrderInstructionDocumentCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.DeleteOrderInstructionDocumentAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
