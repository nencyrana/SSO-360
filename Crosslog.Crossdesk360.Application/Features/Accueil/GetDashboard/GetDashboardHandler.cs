using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Accueil.GetDashboard
{
    public class GetDashboardHandler(IAccueilService accueilService, IHelperService helperService, ILogger<GetDashboardHandler> logger)
        : IRequestHandler<GetDashboardQuery, Result>
    {
        public async Task<Result> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await accueilService.GetDashBoardAsync(request,cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
