using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetPrintLabelGrid
{
    public class GetCollectLabelsHandler(ICollectService collectService,
        IHelperService helperService,
        IUserContext userContext,
        ILogger<GetCommunicationHandler> logger)
        : IRequestHandler<GetCollectLabelsQuery, Result>
    {
        public async Task<Result> Handle(GetCollectLabelsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Guid customerId = userContext.CustomerGuid;
                List<GetCollectes.CollectParcelResult> result = await collectService.GetCollectLabelsAsync(customerId, query.CollectNumber, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
