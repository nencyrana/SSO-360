using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.CloseSupplierOrder
{
    public class CloseSupplierOrderHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        ILogger<CloseSupplierOrderHandler> logger) : IRequestHandler<CloseSupplierOrderQuery, Result>
    {
        public async Task<Result> Handle(CloseSupplierOrderQuery command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierOrderService.CloseSupplierOrderAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
