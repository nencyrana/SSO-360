using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriColis.UpdateMasterAirWayBillState
{
    public class UpdateMasterAirWayBillStateHandler(
      ITriColisService triColisService,
      IHelperService helperService,
      ILogger<UpdateMasterAirWayBillStateHandler> logger)
      : IRequestHandler<UpdateMasterAirWayBillStateCommand, Result>
    {
        public async Task<Result> Handle(UpdateMasterAirWayBillStateCommand request, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await triColisService.UpdateMasterAirWayBillStateAsync(
                    request.MasterAirWayBillId, request.NewState, request.SaveChanges, cancellationToken);

                return Result.Success();
            }, logger);
        }
    }
}
