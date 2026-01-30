using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.GetPack
{
    public class GetPackDetailsHandler(IParcelingService parcelingService, ILogger<GetPackDetailsHandler> logger, IHelperService helperService) : IRequestHandler<GetPackDetailsQuery, Result>
    {
        public async Task<Result> Handle(GetPackDetailsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetPackDetailsResult> result = await parcelingService.GetPackDetailsAsync(query.CustomerId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
