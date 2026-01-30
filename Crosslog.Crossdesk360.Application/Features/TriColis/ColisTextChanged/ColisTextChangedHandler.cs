using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.ColisTextChanged
{
    public class ColisTextChangedHandler(ITriColisService triColisService,
     IHelperService helperService,
     ILogger<ColisTextChangedHandler> logger)
     : IRequestHandler<ColisTextChangedCommand, Result>
    {
        public async Task<Result> Handle(ColisTextChangedCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                var result = await triColisService.ColisTextChangedAsync(request.ColisText, request.ZoneParam,request.ZoneText, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
      
}
