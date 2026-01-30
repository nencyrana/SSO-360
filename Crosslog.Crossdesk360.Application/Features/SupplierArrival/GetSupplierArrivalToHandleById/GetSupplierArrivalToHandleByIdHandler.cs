using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalToHandleById
{
    public class GetSupplierArrivalToHandleByIdHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetSupplierArrivalToHandleByIdHandler> logger, IHelperService helperService) : IRequestHandler<GetSupplierArrivalToHandleByIdQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalToHandleByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierArrivalToHandleByIdResult> result = await supplierArrivalService.GetSupplierArrivalToHandleByIdAsync(query.ArrivalId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
