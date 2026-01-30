using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneChange
{
    public class ZoneTextChangeHandler(IHelperService helperService,
        IAffectationZoneService affectationZoneService,
        ILogger<ZoneTextChangeHandler> logger) : IRequestHandler<ZoneTextChangeCommand, Result>
    {
        public async Task<Result> Handle(ZoneTextChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool result = await affectationZoneService.ZoneTextChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
