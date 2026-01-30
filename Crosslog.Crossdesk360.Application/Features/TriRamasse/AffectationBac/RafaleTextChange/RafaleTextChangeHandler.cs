using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.RafaleTextChange
{
    public class RafaleTextChangeHandler(IHelperService helperService,
        IAffectationBacService affectationBacService,
        ILogger<RafaleTextChangeHandler> logger) : IRequestHandler<RafaleTextChangeQuery, Result>
    {
        public async Task<Result> Handle(RafaleTextChangeQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                RafaleTextChangeResult? result = await affectationBacService.RafaleTextChangeAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
