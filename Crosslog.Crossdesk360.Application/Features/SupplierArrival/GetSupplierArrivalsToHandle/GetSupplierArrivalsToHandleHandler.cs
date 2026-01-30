using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalsToHandle
{
    public class GetSupplierArrivalsToHandleHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetSupplierArrivalsToHandleHandler> logger, IHelperService helperService) : IRequestHandler<GetSupplierArrivalsToHandleQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalsToHandleQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierArrivalsToHandleResult> result = await supplierArrivalService.GetSupplierArrivalsToHandleAsync(query.CustomerGroupId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
