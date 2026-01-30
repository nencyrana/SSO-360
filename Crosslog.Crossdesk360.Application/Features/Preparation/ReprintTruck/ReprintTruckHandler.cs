using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Preparation.ReprintTruck
{
    public class ReprintTruckHandler(IPreparationService preparationService,
        ILogger<ReprintTruckHandler> logger,
        IHelperService helperService) : IRequestHandler<ReprintTruckQuery, Result>
    {
        public async Task<Result> Handle(ReprintTruckQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await preparationService.ReprintTruckAsync(query, cancellationToken);
                return result;
            }, logger);
        }
    }
}
