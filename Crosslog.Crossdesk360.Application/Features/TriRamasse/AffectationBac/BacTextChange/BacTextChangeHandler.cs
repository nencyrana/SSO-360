using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.AffectationBac.BacTextChange
{
    public class BacTextChangeHandler(IHelperService helperService,
        IAffectationBacService affectationBacService,
        ILogger<BacTextChangeHandler> logger) : IRequestHandler<BacTextChangeCommand, Result>
    {
        public async Task<Result> Handle(BacTextChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await affectationBacService.BacTextChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
