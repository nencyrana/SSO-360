using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PreparationAuto.Preparer
{
    public class PreparerHandler(IHelperService helperService,
        IPreparationAutoService preparationAutoService,
        ILogger<PreparerHandler> logger) : IRequestHandler<PreparerCommand, Result>
    {
        public async Task<Result> Handle(PreparerCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                PreparerResult result = await preparationAutoService.PreparerAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
