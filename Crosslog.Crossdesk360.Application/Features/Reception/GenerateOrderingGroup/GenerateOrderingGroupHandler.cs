using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.GenerationEnsemble.GenerateOrderingGroup
{
    public class GenerateOrderingGroupHandler(IReceptionService receptionService, ILogger<GenerateOrderingGroupHandler> logger, IHelperService helperService) : IRequestHandler<GenerateOrderingGroupCommand, Result>
    {
        public async Task<Result> Handle(GenerateOrderingGroupCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<string> result = await receptionService.GenerateOrderingGroupAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
