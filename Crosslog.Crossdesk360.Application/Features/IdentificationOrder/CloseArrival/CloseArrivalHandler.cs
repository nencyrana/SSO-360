using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.IdentificationOrder.CloseArrival
{
    public class CloseArrivalHandler(IHelperService helperService,
        IIdentificationOrderService identificationOrderService,
        ILogger<CloseArrivalHandler> logger) : IRequestHandler<CloseArrivalCommand, Result>
    {
        public async Task<Result> Handle(CloseArrivalCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await identificationOrderService.CloseArrivalOrderAsync(command.ArrivalRetailId, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}