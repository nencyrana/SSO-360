using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.ExportTracking
{
    public class ExportTrackingHandler(IEasyColisService easyColisService,
        IHelperService helperService,
        ILogger<ExportTrackingHandler> logger)
        : IRequestHandler<ExportTrackingQuery, Result>
    {
        public async Task<Result> Handle(ExportTrackingQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                byte[]? result = await easyColisService.ExportTrackingAsync(query.TruckId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
