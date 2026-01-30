using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RafaleTextChange
{
    public class ListeModeleRafaleChangeHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<ListeModeleRafaleChangeHandler> logger) : IRequestHandler<ListeModeleRafaleChangeCommand, Result>
    {
        public async Task<Result> Handle(ListeModeleRafaleChangeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                ListeModeleRafaleChangeResult? data = await listeModeleService.ListeModeleRafaleChangeAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
