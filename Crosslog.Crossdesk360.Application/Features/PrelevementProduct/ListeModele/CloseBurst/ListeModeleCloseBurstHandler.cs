using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.CloseBurst
{
    public class ListeModeleCloseBurstHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<ListeModeleCloseBurstHandler> logger) : IRequestHandler<ListeModeleCloseBurstCommand, Result>
    {
        public async Task<Result> Handle(ListeModeleCloseBurstCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool data = await listeModeleService.CloseBurstModelAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
