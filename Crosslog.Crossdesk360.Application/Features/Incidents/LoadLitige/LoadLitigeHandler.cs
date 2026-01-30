using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.LoadLitige
{
    public class LoadLitigeHandler(IIncidentService incidentService, IHelperService helperService, ILogger<LoadLitigeHandler> logger) : IRequestHandler<LoadLitigeQuery, Result>
    {
        public async Task<Result> Handle(LoadLitigeQuery request , CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LoadLitigeResult result = await incidentService.LoadLitigeAsync(request.Claim, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
