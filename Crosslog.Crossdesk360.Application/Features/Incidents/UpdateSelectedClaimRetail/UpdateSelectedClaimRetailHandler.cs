using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UpdateSelectedClaimRetail
{
    public class UpdateSelectedClaimRetailHandler(IIncidentService incidentService, IHelperService helperService, ILogger<UpdateSelectedClaimRetailHandler> logger)
        : IRequestHandler<UpdateSelectedClaimRetailCommand, Result>
    {
        public async Task<Result> Handle(UpdateSelectedClaimRetailCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await incidentService.UpdateSelectedClaimRetailAsync(request.claimId,request.SelectedValues, request.UnselectedValues, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
