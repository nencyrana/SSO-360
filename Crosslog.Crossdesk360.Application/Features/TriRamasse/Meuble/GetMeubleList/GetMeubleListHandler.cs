using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.TriRamasseServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.TriRamasse.Meuble.GetMeubleList
{
    public class GetMeubleListHandler(IHelperService helperService,
        IMeubleService meubleService,
        ILogger<GetMeubleListHandler> logger) : IRequestHandler<GetMeubleListQuery, Result>
    {
        public async Task<Result> Handle(GetMeubleListQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetMeubleResults result = await meubleService.GetMeubleListAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
