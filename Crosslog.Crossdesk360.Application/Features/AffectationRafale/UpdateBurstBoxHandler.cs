using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.AffectationRafale
{
    public class UpdateBurstBoxHandler(IAffectationRafaleService preTriAffectationService, ILogger<UpdateBurstBoxHandler> logger, IHelperService helperService) : IRequestHandler<UpdateBurstBoxCommand, Result>
    {
        public async Task<Result> Handle(UpdateBurstBoxCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await preTriAffectationService.AllocateBurstToBoxAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
