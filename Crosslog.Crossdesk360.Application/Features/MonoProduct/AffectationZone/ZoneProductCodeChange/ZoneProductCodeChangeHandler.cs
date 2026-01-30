using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.MonoProductService;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.MonoProduct.AffectationZone.ZoneProductCodeChange
{
    public class ZoneProductCodeChangeHandler(IHelperService helperService,
        IAffectationZoneService affectationZoneService,
        ILogger<ZoneProductCodeChangeHandler> logger) : IRequestHandler<ZoneProductCodeChangeCommand, Result>
    {
        public async Task<Result> Handle(ZoneProductCodeChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<ZoneResult> result = await affectationZoneService.ProductTextChangeAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
