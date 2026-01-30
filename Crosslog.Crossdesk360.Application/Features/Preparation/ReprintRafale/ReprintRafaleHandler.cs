using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintRafale
{
    public class ReprintRafaleHandler(IPreparationService preparationService,
        ILogger<ReprintRafaleHandler> logger,
        IHelperService helperService) : IRequestHandler<ReprintRafaleCommand, Result>
    {
        public async Task<Result> Handle(ReprintRafaleCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await preparationService.ReprintRafaleAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
