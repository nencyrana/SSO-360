using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Application.Features.Incidents.LoadReport
{
    public class LoadReportHandler(IIncidentService incidentService, ILogger<LoadReportHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<LoadReportQuery, Result>
    {
        public async Task<Result> Handle(LoadReportQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<ItemListResult> result = await incidentService.LoadReportAsync(customerId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
