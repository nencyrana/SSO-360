using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.ValidateOrderReturn
{
    public class ValidateOrderReturnHandler(IReturnService returnService, ILogger<ValidateOrderReturnHandler> logger, IHelperService helperService) : IRequestHandler<ValidateOrderReturnCommand, Result>
    {
        public async Task<Result> Handle(ValidateOrderReturnCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                return await returnService.ValidateOrderReturnAsync(command, cancellationToken);
            }, logger);
        }
    }
}
