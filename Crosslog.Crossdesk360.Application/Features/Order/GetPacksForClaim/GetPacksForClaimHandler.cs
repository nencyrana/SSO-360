using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Order.CreateLitige;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPacksForClaim
{
    public class GetPacksForClaimHandler(ILogger<GetPacksForClaimHandler> logger,
        IPackService packService,
        IHelperService helperService) : IRequestHandler<GetPacksForClaimQuery, Result>
    {
        public async Task<Result> Handle(GetPacksForClaimQuery query, CancellationToken ctx)
        {
            return await helperService.ReturnResultAsync(async () =>
            {

                List<ClaimRetailResult> claimRetails = await packService.GetPacksForClaimAsync(query, ctx);
                return Result.Success(claimRetails);
            }, logger);
        }
    }
}
