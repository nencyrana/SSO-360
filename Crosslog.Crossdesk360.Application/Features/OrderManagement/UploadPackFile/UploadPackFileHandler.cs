using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelOrderOnBlockingInstruction;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.UploadPackFile
{
    public class UploadPackFileHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<CancelOrderOnBlockingInstructionHandler> logger)
            : IRequestHandler<UploadPackFileCommand, Result>
    {
        public async Task<Result> Handle(UploadPackFileCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.UploadPackFileAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
