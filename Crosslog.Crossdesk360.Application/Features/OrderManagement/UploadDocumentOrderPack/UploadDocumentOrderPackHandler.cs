using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrderPack
{
    public class UploadDocumentOrderPackHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<UploadDocumentOrderPackHandler> logger)
            : IRequestHandler<UploadDocumentOrderPackCommand, Result>
    {
        public async Task<Result> Handle(UploadDocumentOrderPackCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UploadDocumentOrderPackAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
