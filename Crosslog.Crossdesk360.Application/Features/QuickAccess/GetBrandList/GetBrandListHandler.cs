using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetBrandList
{
    public class GetBrandListHandler(IBrandService brandService,
        IHelperService helperService,
        ILogger<GetBrandListHandler> logger) : IRequestHandler<GetBrandListQuery, Result>
    {
        public async Task<Result> Handle(GetBrandListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetBrandListResult> result = await brandService.GetBrandListCacheAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
