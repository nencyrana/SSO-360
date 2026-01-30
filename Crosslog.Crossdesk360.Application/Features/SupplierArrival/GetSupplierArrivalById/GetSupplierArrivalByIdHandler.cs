using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalById
{
    public class GetSupplierArrivalByIdHandler(ISupplierArrivalService supplierArrivalService, ILogger<GetSupplierArrivalByIdHandler> logger, IHelperService helperService) : IRequestHandler<GetSupplierArrivalByIdQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalByIdQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetSupplierArrivalByIdResult? result = await supplierArrivalService.GetSupplierArrivalByIdAsync(query.ArrivalRetailId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
