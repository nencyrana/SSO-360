using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis.ExportTracking;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.CheckCollectRequest
{
    public class CheckCollectRequestHandler(ICollectService collectService,
        IHelperService helperService,
        IUserContext userContext,
        ILogger<ExportTrackingHandler> logger)
        : IRequestHandler<CheckCollectRequestQuery, Result>
    {
        public async Task<Result> Handle(CheckCollectRequestQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Guid customerGuid = userContext.CustomerGuid;
                int customerId = userContext.CustomerId;
                var result = await collectService.CheckCollectRequestAsync(customerGuid, customerId, query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
