using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.ReadLotDate
{
    public class ReadLotDateHandler(IToolsService toolsService, ILogger<ReadLotDateHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<ReadLotDateQuery, Result>
    {
        public async Task<Result> Handle(ReadLotDateQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await toolsService.ReadLotDateAsync(userContext.CustomerId, query.LotDate, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
