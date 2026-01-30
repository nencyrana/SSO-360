using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimAttachments
{
    public class GetClaimAttachmentsHandler(IFileService fileService, IHelperService helperService, ILogger<GetClaimAttachmentsHandler> logger)
       : IRequestHandler<GetClaimAttachmentsQuery, Result>
    {
        public async Task<Result> Handle(GetClaimAttachmentsQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await fileService.GetClaimAttachmentsAsync(request.ClaimId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
