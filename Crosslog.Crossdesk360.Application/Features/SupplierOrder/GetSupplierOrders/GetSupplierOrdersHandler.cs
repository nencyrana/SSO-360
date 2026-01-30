using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrders
{
    public class GetSupplierOrdersHandler(IHelperService helperService, 
        ISupplierOrderService supplierOrderService,
        ILogger<GetSupplierOrdersHandler> logger) : IRequestHandler<GetSupplierOrdersQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierOrdersQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierOrdersResult> data = await supplierOrderService.GetSupplerOrdersAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
