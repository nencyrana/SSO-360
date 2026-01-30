using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Stockage.Retour.UpdateOrderReturn
{
    public class UpdateOrderReturnHandler(IReturnService returnService, ILogger<UpdateOrderReturnHandler> logger, IHelperService helperService) : IRequestHandler<UpdateOrderReturnCommand, Result>
    {
        public async Task<Result> Handle(UpdateOrderReturnCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await returnService.UpdateOrderReturnAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
