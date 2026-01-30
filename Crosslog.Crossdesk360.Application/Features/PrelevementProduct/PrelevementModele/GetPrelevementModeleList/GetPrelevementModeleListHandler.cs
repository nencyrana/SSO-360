using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.ListeModele.PrelevementModele.GetPrelevementModeleList
{
    public class GetPrelevementModeleListHandler(IHelperService helperService,
        IPrelevementProductService listeModeleService,
        ILogger<GetPrelevementModeleListHandler> logger) : IRequestHandler<GetPrelevementModeleListQuery, Result>
    {
        public async Task<Result> Handle(GetPrelevementModeleListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<PickingResult> data = await listeModeleService.GetBurstModelRetailAsync(query.BurstModelId, false, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
