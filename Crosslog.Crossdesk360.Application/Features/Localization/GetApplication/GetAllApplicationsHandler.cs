using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Menus.Get;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Localization.GetApplication
{
    public class GetAllApplicationsHandler(IApplicationService applicationService, ILogger<GetAllApplicationsHandler> logger, IHelperService helperService) : IRequestHandler<GetAllApplicationsQuery, Result>
    {
        public async Task<Result> Handle(GetAllApplicationsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ApplicationResult>? result = await applicationService.GetAllAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
            
        }
    }
}
