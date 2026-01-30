using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.GetSupplierOrderRetail
{
    public class GetSupplierOrderRetailHandler(IHelperService helperService,
        IIdentificationOrderService identificationOrderService,
        ILogger<GetSupplierOrderRetailHandler> logger) : IRequestHandler<GetSupplierOrderRetailQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierOrderRetailQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                SupplierOrderRetailResult data = await identificationOrderService.GetSupplierOrdersRetailsAsync(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
