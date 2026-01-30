using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.Stockage.Retour.Results;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateCommandeFournisseurProduct
{
    public class UpdateCommandeFournisseurProductHandler(IReceptionService receptionService, ILogger<UpdateCommandeFournisseurProductHandler> logger, IHelperService helperService) : IRequestHandler<UpdateCommandeFournisseurProductCommand, Result>
    {
        public async Task<Result> Handle(UpdateCommandeFournisseurProductCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                LigneCommandeFournisseurEntity result = await receptionService.UpdateCommandeFournisseurProductAsync(command, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
