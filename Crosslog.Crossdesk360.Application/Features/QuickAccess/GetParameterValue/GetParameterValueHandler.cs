using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetParameterValue
{
    public class GetParameterValueHandler(IGlobalCustomerService globalCustomerService,IHelperService helperService,
        IUserContext userContext,
        ILogger<GetParameterValueHandler> logger) : IRequestHandler<GetParameterValueQuery, Result>
    {
        public async Task<Result> Handle(GetParameterValueQuery request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                Dictionary<string, string> result = await globalCustomerService.GetParametersValueAsync(
                    customerId,
                    request.ParameterName,
                    cancellationToken);

                return Result.Success(result);
            }, logger);
        }
    }
}
