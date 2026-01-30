using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetIdentificationOrders
{
    public class IdentificationOrderHandler(IHelperService helperService,
        IIdentificationOrderService identificationOrderService,
        ILogger<IdentificationOrderHandler> logger) : IRequestHandler<IdentificationOrderQuery, Result>
    {
        public async Task<Result> Handle(IdentificationOrderQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                IdentificationOrderListResult data = await identificationOrderService.GetSupplierOrdersListAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
