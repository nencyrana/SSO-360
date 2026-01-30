using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.GetCommunication
{
    public class GetCommunicationHandler(IEasyColisService easyColisService,
        IHelperService helperService,
        ILogger<GetCommunicationHandler> logger)
        : IRequestHandler<GetCommunicationQuery, Result>
    {
        public async Task<Result> Handle(GetCommunicationQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                GetCommunicationResult result = await easyColisService.GetCommunicationAsync(cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
