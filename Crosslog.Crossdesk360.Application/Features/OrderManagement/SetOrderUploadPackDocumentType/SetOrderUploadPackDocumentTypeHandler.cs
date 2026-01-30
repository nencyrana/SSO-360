using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.SetOrderUploadPackDocumentType
{
    public class SetOrderUploadPackDocumentTypeHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<SetOrderUploadPackDocumentTypeHandler> logger)
            : IRequestHandler<SetOrderUploadPackDocumentTypeCommand, Result>
    {
        public async Task<Result> Handle(SetOrderUploadPackDocumentTypeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.SetOrderUploadPackDocumentTypeAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
