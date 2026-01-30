using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.DeleteClaimAttachment
{
    public class DeleteClaimAttachmentHandler(IFileService fileService, IHelperService helperService, ILogger<DeleteClaimAttachmentHandler> logger)
       : IRequestHandler<DeleteClaimAttachmentCommand, Result>
    {
        public async Task<Result> Handle(DeleteClaimAttachmentCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await fileService.DeleteClaimAttachmentAsync(request.ClaimId, request.FileName);
                return Result.Success();
            }, logger);
        }
    }
}
