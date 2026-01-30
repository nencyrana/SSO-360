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

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UpdateClaimDestinataire
{
    public class UpdateClaimDestinataireHandler(IIncidentService incidentService, IHelperService helperService, ILogger<UpdateClaimDestinataireHandler> logger)
       : IRequestHandler<UpdateClaimDestinataireCommand, Result>
    {
        public async Task<Result> Handle(UpdateClaimDestinataireCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await incidentService.UpdateClaimDestinataireAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
