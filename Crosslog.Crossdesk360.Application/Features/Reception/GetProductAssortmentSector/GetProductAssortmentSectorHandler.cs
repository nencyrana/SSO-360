using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.GetProductAssortmentSector
{
    public class GetProductAssortmentSectorHandler(IReceptionService receptionService, ILogger<GetProductAssortmentSectorHandler> logger, IHelperService helperService) : IRequestHandler<GetProductAssortmentSectorQuery, Result>
    {
        public async Task<Result> Handle(GetProductAssortmentSectorQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await receptionService.GetProductAssortmentSectorAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
