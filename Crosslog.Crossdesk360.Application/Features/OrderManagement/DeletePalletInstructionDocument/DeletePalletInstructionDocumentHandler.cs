using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.DeletePalletInstructionDocument
{
    public class DeletePalletInstructionDocumentHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<DeletePalletInstructionDocumentHandler> logger)
            : IRequestHandler<DeletePalletInstructionDocumentCommand, Result>
    {
        public async Task<Result> Handle(DeletePalletInstructionDocumentCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.DeletePalletInstructionDocumentAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
