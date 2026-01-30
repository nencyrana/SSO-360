using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.EditPackageList
{
    public class EditPackageListHandler(IIncidentService incidentService,IHelperService helperService, ILogger<EditPackageListHandler> logger)
      : IRequestHandler<EditPackageListQuery, Result>
    {
        public async Task<Result> Handle(EditPackageListQuery request, CancellationToken cancellationToken) 
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await incidentService.GetEditPackageListAsync(request.ClaimId,
                    request.ClaimMature,request.OrderNumber, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
       
    }
}
