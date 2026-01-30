using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.CreateEnsemble
{
    public class CreateEnsembleHandler(IReturnService returnService, ILogger<CreateEnsembleHandler> logger, IHelperService helperService) : IRequestHandler<CreateEnsembleCommand, Result>
    {
        public async Task<Result> Handle(CreateEnsembleCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string response = await returnService.CreateEnsembleAsync(command, cancellationToken);
                return Result.Success(response);
            }, logger);
        }
    }
}