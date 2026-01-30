using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.GetSupplieOrderStorage
{
    public class GetSupplierOrderStorageHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<GetSupplierOrderStorageHandler> logger) : IRequestHandler<GetSupplierOrderStorageQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierOrderStorageQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetSupplierOrderStorageResult> data = await supplierOrderService.GetSupplierOrderStorageAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
