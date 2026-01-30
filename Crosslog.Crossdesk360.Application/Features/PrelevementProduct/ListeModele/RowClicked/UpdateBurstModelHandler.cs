using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.PrelevementProduct.ListeModele.RowClicked
{
    public class UpdateBurstModelHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<UpdateBurstModelHandler> logger) : IRequestHandler<UpdateBurstModelCommand, Result>
    {
        public async Task<Result> Handle(UpdateBurstModelCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                bool data = await listeModeleService.UpdateBurstModelLoginAsync(command, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
