using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateRetour
{
    public class ValidateRetourHandler(IReturnService returnService, ILogger<ValidateRetourHandler> logger, IHelperService helperService) : IRequestHandler<ValidateRetourCommand, Result>
    {
        public async Task<Result> Handle(ValidateRetourCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await returnService.ValidateRetourAsync(command, cancellationToken);
            }, logger);
        }
    }
}
