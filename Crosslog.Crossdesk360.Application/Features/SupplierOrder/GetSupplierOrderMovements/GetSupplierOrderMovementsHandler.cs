using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderMovements
{
    public class GetSupplierOrderMovementsHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<GetSupplierOrderMovementsHandler> logger) : IRequestHandler<GetSupplierOrderMovementsQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierOrderMovementsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierOrderMovementsResult> data = await supplierOrderService.GetSupplierOrderMovementsAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
