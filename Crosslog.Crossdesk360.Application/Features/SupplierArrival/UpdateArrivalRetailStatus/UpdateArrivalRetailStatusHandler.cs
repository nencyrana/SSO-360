using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.SupplierArrival.UpdateArrivalRetailStatus
{
    public class UpdateArrivalRetailStatusHandler(ISupplierArrivalService supplierArrivalService, ILogger<UpdateArrivalRetailStatusHandler> logger, IHelperService helperService) : IRequestHandler<UpdateArrivalRetailStatusCommand, Result>
    {
        public async Task<Result> Handle(UpdateArrivalRetailStatusCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await supplierArrivalService.UpdateArrivalRetailStatusAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
