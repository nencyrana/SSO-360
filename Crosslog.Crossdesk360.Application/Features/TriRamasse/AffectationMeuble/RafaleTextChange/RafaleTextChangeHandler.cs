using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationMeuble.RafaleTextChange
{
    public class RafaleTextChangeHandler(IHelperService helperService,
        IAffectationMeubleService affectationMeubleService,
        ILogger<RafaleTextChangeHandler> logger) : IRequestHandler<RafaleTextChangeCommand, Result>
    {
        public async Task<Result> Handle(RafaleTextChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                RafaleTextChangeResult result = await affectationMeubleService.RafaleTextChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
