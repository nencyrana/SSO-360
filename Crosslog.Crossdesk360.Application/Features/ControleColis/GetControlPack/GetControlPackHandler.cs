using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ControleColis.GetControlPack
{
    public class GetControlPackHandler(
     IControleColisService controleColisService,
     IHelperService helperService,
     ILogger<GetControlPackHandler> logger)
     : IRequestHandler<GetControlPackQuery, Result>
    {
        public async Task<Result> Handle(GetControlPackQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetControlPackResult result = await controleColisService.GetControlPackAsync(query.BoxNumber, query.ProductCode ?? string.Empty, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
