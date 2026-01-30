using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetLastestPackForCustomer
{
    public class GetLatestPackForCustomerHandler(IEasyColisService easyColisService, ILogger<GetLatestPackForCustomerHandler> logger, IHelperService helperService) : IRequestHandler<GetLatestPackForCustomerQuery, Result>
    {
        public async Task<Result> Handle(GetLatestPackForCustomerQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                IEnumerable<GetLatestPackForCustomerResult> result = await easyColisService.GetLatestPackForCustomerAsync(true, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
