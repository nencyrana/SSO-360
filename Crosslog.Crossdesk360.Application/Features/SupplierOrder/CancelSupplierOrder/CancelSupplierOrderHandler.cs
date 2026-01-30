using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.CancelSupplierOrder
{
    public class CancelSupplierOrderHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<GetSupplierOrdersHandler> logger) : IRequestHandler<CancelSupplierOrderQuery, Result>
    {
        public async Task<Result> Handle(CancelSupplierOrderQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierOrderService.CancelSupplierOrderAsync(query, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
