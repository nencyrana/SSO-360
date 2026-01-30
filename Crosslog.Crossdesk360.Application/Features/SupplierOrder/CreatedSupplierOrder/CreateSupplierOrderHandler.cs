using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.CreatedSupplierOrder
{
    public class CreateSupplierOrderHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        IMessageService messageService,
        ILogger<CreateSupplierOrderHandler> logger) : IRequestHandler<CreateSupplierOrderCommand, Result>
    {
        public async Task<Result> Handle(CreateSupplierOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierOrderService.CreateSupplierOrderAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
