using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.DownloadFacture
{
    public class DownloadFactureHandler(IIncidentService incidentService ,IHelperService helperService, ILogger<DownloadFactureHandler> logger)
      : IRequestHandler<DownloadFactureQuery, Result>
    {
        public async Task<Result> Handle(DownloadFactureQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var fileData = await incidentService.DownloadFactureAsync(request.claimId,request.orderNumber,cancellationToken);
                return Result.Success(fileData);
            }, logger);
        }
    }
}
