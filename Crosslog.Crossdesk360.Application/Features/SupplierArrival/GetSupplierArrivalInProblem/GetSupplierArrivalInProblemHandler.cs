using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem
{
    public class GetSupplierArrivalInProblemHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetSupplierArrivalInProblemHandler> logger, IHelperService helperService) : IRequestHandler<GetSupplierArrivalInProblemQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalInProblemQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierArrivalInProblemResult> result = await supplierArrivalService.GetSupplierArrivalInProblemAsync(query.State, query.CustomerGroupId, query.IsByCustomerGroup,cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
} 