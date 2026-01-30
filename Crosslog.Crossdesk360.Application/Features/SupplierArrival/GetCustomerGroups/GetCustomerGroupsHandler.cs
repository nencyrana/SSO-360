using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetCustomerGroups
{
    public class GetCustomerGroupsHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetCustomerGroupsHandler> logger, IHelperService helperService) : IRequestHandler<GetCustomerGroupsQuery, Result>
    {
        public async Task<Result> Handle(GetCustomerGroupsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetCustomerGroupsResult> result = await supplierArrivalService.GetCustomerGroupsAsync(query.CustomerGroupName,query.CustomerGroupTypeId, query.CustomerGroupId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
