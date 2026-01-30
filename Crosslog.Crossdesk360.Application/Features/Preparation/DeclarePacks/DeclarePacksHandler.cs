using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.DeclarePacks
{
    public class DeclarePacksHandler(IPreparationService preparationService,
        ILogger<DeclarePacksHandler> logger,
        IHelperService helperService) : IRequestHandler<DeclarePacksCommand, Result>
    {
        public async Task<Result> Handle(DeclarePacksCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await preparationService.DeclarePacksAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
