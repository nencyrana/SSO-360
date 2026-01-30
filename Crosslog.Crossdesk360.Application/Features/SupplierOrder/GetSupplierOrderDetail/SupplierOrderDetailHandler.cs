using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderDetail
{
    public class SupplierOrderDetailHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<SupplierOrderDetailHandler> logger) : IRequestHandler<SupplierOrderDetailQuery, Result>
    {
        public async Task<Result> Handle(SupplierOrderDetailQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetSupplierOrdersResult data = await supplierOrderService.GetSupplierOrderDetailAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
