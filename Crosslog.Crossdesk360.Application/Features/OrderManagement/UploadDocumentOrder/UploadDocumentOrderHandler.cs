using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadDocumentOrder
{
    public class UploadDocumentOrderHandler(ILogger<UploadDocumentOrderHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<UploadDocumentOrderCommand, Result>
    {
        public async Task<Result> Handle(UploadDocumentOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UploadDocumentOrderAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
