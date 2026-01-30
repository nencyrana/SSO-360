using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalContact
{
    public class GetSupplierArrivalContactHandler(
       ISupplierArrivalService supplierArrivalService,
       IHelperService helperService,
       ILogger<GetSupplierArrivalContactHandler> logger)
       : IRequestHandler<GetSupplierArrivalContactQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalContactQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<SupplierArrivalContactResult> result = await supplierArrivalService.GetSupplierArrivalContactAsync(request ,cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
