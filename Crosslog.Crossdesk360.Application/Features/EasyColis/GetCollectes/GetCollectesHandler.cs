using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes
{
    public class GetCollectesHandler(ICollectService collectService,
        IHelperService helperService,
        ILogger<GetCollectesHandler> logger,
        IUserContext userContext) : IRequestHandler<GetCollectesQuery, Result>
    {
        public async Task<Result> Handle(GetCollectesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Guid customerGuid = userContext.CustomerGuid;
                int customerId = userContext.CustomerId;
                short bagCount = await collectService.GetBagCountAsync(customerGuid, cancellationToken);
                List<UpcomingCollectesResult> upcomingCollects = await collectService.LoadUpcomingCollectsAsync(customerId, customerGuid, cancellationToken);
                EstablishmentResult establishment = await collectService.GetEstablishmentAsync(customerGuid, cancellationToken);

                GetCollectesResult response = new GetCollectesResult
                {
                    BagCount = bagCount,
                    Collects = upcomingCollects,
                    Establishment = establishment
                };
                return Result.Success(response);
            }, logger);
        }
    }
}
