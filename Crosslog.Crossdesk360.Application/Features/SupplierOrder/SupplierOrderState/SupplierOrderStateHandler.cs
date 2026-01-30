using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierOrder.SupplierOrderState
{
    public class SupplierOrderStateHandler(ISupplierOrderService supplierOrderService,
        IMessageService messageService,
        ILogger<SupplierOrderStateHandler> logger,
        IHelperService helperService) : IRequestHandler<SupplierOrderStatesQuery, Result>
    {
        public async Task<Result> Handle(SupplierOrderStatesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<SupplierOrderStateResult> supplierOrderStates = await supplierOrderService.GetSupplierOrderStateAsync(cancellationToken);
                if (supplierOrderStates != null) return Result.Success(supplierOrderStates);

                return Result.Failure(await messageService.GetErrorMessage(ClientErrors.NoProductFound, cancellationToken));
            }, logger);
        }
    }
}
