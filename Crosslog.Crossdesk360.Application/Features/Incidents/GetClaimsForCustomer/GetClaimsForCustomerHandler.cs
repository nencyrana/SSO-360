using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Product.AddUpdateMappingRecords;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.EFQueryResults;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.GetClaimsForCustomer
{
    public class GetClaimsForCustomerHandler(IIncidentService incidentService, IHelperService helperService, IMessageService messageService, ILogger<GetClaimsForCustomerHandler> logger)
     : IRequestHandler<GetClaimsForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetClaimsForCustomerQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ClaimForCustomersEFQueryResult> result = await incidentService.GetClaimsForCustomerAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
