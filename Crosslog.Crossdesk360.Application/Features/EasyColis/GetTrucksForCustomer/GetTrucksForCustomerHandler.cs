using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetTrucksForCustomer
{
    public class GetTrucksForCustomerHandler(ILogger<GetTrucksForCustomerHandler> logger,
        IEasyColisService easyColisService,
        IGlobalCustomerService globalCustomerService,
        IUserContext userContext,
        IHelperService helperService) : IRequestHandler<GetTrucksForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetTrucksForCustomerQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                List<TruckResult> trucks = await easyColisService.GetTruckForCustomerAsync(query, cancellationToken);
                bool trackingRights = await globalCustomerService.GetParameterValueAsync(customerId,
                    AppConsts.EasyColisConsts.EXPORT_TRACKING, cancellationToken) == "1";

                return Result.Success(new GetTrucksResult
                {
                    Trucks = trucks,
                    HasTrackingRights = trackingRights
                });
            }, logger);
        }
    }
}
