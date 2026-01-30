using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.UpdateSupplierOrder
{
    public class UpdateSupplierOrderHandler(IHelperService helperService,
        ISupplierOrderService supplierOrderService,
        IMessageService messageService,
        ILogger<UpdateSupplierOrderHandler> logger) : IRequestHandler<UpdateSupplierOrderCommand, Result>
    {
        public async Task<Result> Handle(UpdateSupplierOrderCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await supplierOrderService.UpdateSupplierOrderAsync(command, cancellationToken);
                return result ? Result.Success(message: await messageService.GetLocalizedMessageAsync(SuccessResult.OrderSaved)) : Result.Failure(await messageService.GetErrorMessage(ClientErrors.OrderNotSaved, cancellationToken));
            }, logger);
        }
    }
}
