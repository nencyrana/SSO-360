using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UploadAttachments
{
    namespace Crosslog.Crossdesk360.Application.Features.Attachments.Upload
    {
        public class UploadAttachmentsHandler(IFileService fileService, IHelperService helperService, ILogger<UploadAttachmentsHandler> logger)
            : IRequestHandler<UploadAttachmentsCommand, Result>
        {
            public async Task<Result> Handle(UploadAttachmentsCommand request, CancellationToken cancellationToken)
            {
                return await helperService.ReturnResultAsync(async () =>
                {
                    string fileUrl = await fileService.UploadFileAsync(request.claimId,request.File,cancellationToken);
                    return Result.Success(fileUrl);
                }, logger);
            }
        }
    }

}
