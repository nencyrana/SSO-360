using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.GetProductCode
{
    public class GetProductCodeHandler(
     IControleColisService controleColisService,
     IHelperService helperService,
     ILogger<GetProductCodeHandler> logger)
     : IRequestHandler<GetProductCodeQuery, Result>
    {
        public async Task<Result> Handle(GetProductCodeQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await controleColisService.GetProductCodeAsync(query.ProductCode, cancellationToken: cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
