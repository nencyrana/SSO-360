using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplierOrderLines
{
    public class GetSupplierOrderLinesHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<GetSupplierOrderLinesHandler> logger) : IRequestHandler<GetSupplierOrderLinesQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierOrderLinesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierOrderLinesResult> data = await supplierOrderService.GetSupplierOrderLinesAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
