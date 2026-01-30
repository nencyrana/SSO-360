using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.ValidateReception
{
    public class ValidateReceptionHandler(IReceptionService receptionService, ILogger<ValidateReceptionHandler> logger, IHelperService helperService) : IRequestHandler<ValidateReceptionCommand, Result>
    {
        public async Task<Result> Handle(ValidateReceptionCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                ValidateReceptionResult result = await receptionService.ValidateReceptionAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
