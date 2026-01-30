using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.SupplierArrival.GetSupplierArrivalInProblem;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.LoadCalendarData
{
    public class LoadCalendarDataHandler(ISupplierArrivalService supplierArrivalService, ILogger<LoadCalendarDataHandler> logger, IHelperService helperService) : IRequestHandler<LoadCalendarDataQuery, Result>
    {
        public async Task<Result> Handle(LoadCalendarDataQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LoadCalendarDataResult result = await supplierArrivalService.LoadCalendarDataAsync(query.Week, query.Month, query.Year, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
