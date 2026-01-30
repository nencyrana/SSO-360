using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePackInstructionDocument;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeleteOrderInstructionDocumentForGroup
{
    public class DeleteOrderInstructionDocumentForGroupHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<DeleteOrderInstructionDocumentForGroupHandler> logger)
            : IRequestHandler<DeleteOrderInstructionDocumentForGroupCommand, Result>
    {
        public async Task<Result> Handle(DeleteOrderInstructionDocumentForGroupCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.DeleteOrderInstructionDocumentForGroupAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
