using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.UpdateLitigeState
{
    internal class UpdateLitigeStateHandler(IIncidentService incidentService, ILogger<UpdateLitigeStateHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<UpdateLitigeStateCommand, Result>
    {
        public async Task<Result> Handle(UpdateLitigeStateCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string login = userContext.UserName;
                Result result = await incidentService.UpdateLitigeStateAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
