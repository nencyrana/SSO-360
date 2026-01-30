using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsReportForCustomer
{
    public class GetClaimsReportForCustomerHandler(IIncidentService incidentService, IHelperService helperService, ILogger<GetClaimsReportForCustomerHandler> logger)
        : IRequestHandler<GetClaimsReportForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetClaimsReportForCustomerQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await incidentService.GetClaimsReportForCustomerAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
