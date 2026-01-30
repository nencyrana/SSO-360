using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductReserve
{
    public class UpdateProductReserveHandler(IRangementService rangementService, ILogger<UpdateProductReserveHandler> logger, IHelperService helperService) : IRequestHandler<UpdateProductReserveCommand, Result>
    {
        public async Task<Result> Handle(UpdateProductReserveCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await rangementService.UpdateProductReserveAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
