using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.GetPrelevementList
{
    public class GetPrelevementListHandler(IHelperService helperService,
        IPrelevementService prelevementService,
        ILogger<GetPrelevementListHandler> logger) : IRequestHandler<GetPrelevementListQuery, Result>
    {
        public async Task<Result> Handle(GetPrelevementListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                PickingPageLoadResult data = await prelevementService.GetPrelevementList(query, cancellationToken);
                return Result.Success(data);
            }, logger);
        }
    }
}
