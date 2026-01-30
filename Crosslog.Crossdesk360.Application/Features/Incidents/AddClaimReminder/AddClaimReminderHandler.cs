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

namespace Crosslog.Crossdesk360.Application.Features.Incidents.AddClaimReminder
{
    public class AddClaimReminderHandler(IIncidentService incidentService,IHelperService helperService, ILogger<AddClaimReminderHandler> logger)
         : IRequestHandler<AddClaimReminderCommand, Result>
    {
        public async Task<Result> Handle(AddClaimReminderCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await incidentService.AddClaimReminderAsync(request.ClaimId, request.ReminderDate,request.ReminderComment, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
