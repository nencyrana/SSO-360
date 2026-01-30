using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPalletDocumentType
{
    public class SetOrderUploadPalletDocumentTypeHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<SetOrderUploadPalletDocumentTypeHandler> logger)
            : IRequestHandler<SetOrderUploadPalletDocumentTypeCommand, Result>
    {
        public async Task<Result> Handle(SetOrderUploadPalletDocumentTypeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.SetOrderUploadPalletDocumentTypeAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
