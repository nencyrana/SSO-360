using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblemByCustomerGroup
{
    public class GetSupplierArrivalInProblemByCustomerGroupHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetSupplierArrivalInProblemByCustomerGroupHandler> logger, IHelperService helperService) : IRequestHandler<GetSupplierArrivalInProblemByCustomerGroupQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalInProblemByCustomerGroupQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierArrivalInProblemResult> result = await supplierArrivalService.GetSupplierArrivalInProblemByCustomerGroupAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
