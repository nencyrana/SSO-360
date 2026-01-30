using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBillingTypes
{
    public class GetBillingTypesHandler(IQuickAccessService quickAccessService,IHelperService helperService,
        ILogger<GetBillingTypesHandler> logger) : IRequestHandler<GetBillingTypesQuery, Result>
    {
        public async Task<Result> Handle(GetBillingTypesQuery request,
            CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<CustomerParameterValueResult> billingTypes = await quickAccessService.GetBillingTypesAsync(cancellationToken);
                return Result.Success(billingTypes);
            }, logger);
        }
    }
}
