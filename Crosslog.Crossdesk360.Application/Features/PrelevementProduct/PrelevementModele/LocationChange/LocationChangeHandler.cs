using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.LocationChange
{
    public class LocationChangeHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<LocationChangeHandler> logger) : IRequestHandler<LocationChangeCommand, Result>
    {
        public async Task<Result> Handle(LocationChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LocationMobileResult data = await listeModeleService.LocationChangeAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
