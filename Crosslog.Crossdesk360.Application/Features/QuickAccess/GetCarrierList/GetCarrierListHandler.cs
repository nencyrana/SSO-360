using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.QuickAccess.GetCarrierList
{
    public class GetCarrierListHandler(IQuickAccessService quickAccessService, IHelperService helperService, ILogger<GetCarrierListHandler> logger) : IRequestHandler<GetCarrierListQuery, Result>
    {
        public async Task<Result> Handle(GetCarrierListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetCarrierListResult> result = await quickAccessService.GetCarrierListCacheAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
