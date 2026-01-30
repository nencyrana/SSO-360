using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForDay
{
    public class GetSupplierArrivalForDayHandler(ISupplierArrivalService supplierArrivalService,IHelperService helperService,ILogger<GetSupplierArrivalForDayHandler> logger)
            : IRequestHandler<GetSupplierArrivalForDayQuery, Result>
        {
            public async Task<Result> Handle(GetSupplierArrivalForDayQuery request, CancellationToken cancellationToken)
            {
                return await helperService.ReturnResultAsync(async () =>
                {
                    List<SupplierArrivalResult> result = await supplierArrivalService.GetSupplierArrivalForDayAsync(request,
                        cancellationToken);
                    return Result.Success(result);
                }, logger);
            }
        }
}
