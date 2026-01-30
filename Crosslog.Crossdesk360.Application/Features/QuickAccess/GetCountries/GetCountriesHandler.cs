using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCountries
{
    public class GetCountriesHandler(IQuickAccessService quickAccessService, IHelperService helperService, ILogger<GetCountriesHandler> logger) : IRequestHandler<GetCountriesQuery, Result>
    {
        public async Task<Result> Handle(GetCountriesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetCountriesResult> result = await quickAccessService.GetCountriesCacheAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
