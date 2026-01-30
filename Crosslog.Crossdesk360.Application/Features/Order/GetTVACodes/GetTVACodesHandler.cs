using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetTvaCodes
{
    public class GetTvaCodesHandler(IHelperService helperService,
        ILogger<GetTvaCodesHandler> logger,
        ITaxService taxService) : IRequestHandler<GetTvaCodesQuery, Result>
    {
        public async Task<Result> Handle(GetTvaCodesQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<GetTvaCodesResult> result = await taxService.GetTvaCodesAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
