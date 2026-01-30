using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalForWeek
{
    public class GetSupplierArrivalForWeekHandler(
       ISupplierArrivalService supplierArrivalService,
       IHelperService helperService,
       ILogger<GetSupplierArrivalForWeekHandler> logger)
       : IRequestHandler<GetSupplierArrivalForWeekQuery, Result>
    {
        public async Task<Result> Handle(GetSupplierArrivalForWeekQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<LoadCalendarData.SupplierArrivalGridResult> result = await supplierArrivalService.GetSupplierArrivalForWeekAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
