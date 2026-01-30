using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimReminder;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimEvent
{
    public class AddClaimEventHandler(IIncidentService incidentService, IHelperService helperService, ILogger<AddClaimEventHandler> logger)
         : IRequestHandler<AddClaimEventCommand, Result>
    {
        public async Task<Result> Handle(AddClaimEventCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await incidentService.AddClaimEventAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
