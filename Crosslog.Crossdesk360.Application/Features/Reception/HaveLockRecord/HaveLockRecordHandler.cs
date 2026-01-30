using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.HaveLockRecord
{
    public class HaveLockRecordHandler(IReceptionService receptionService, ILogger<HaveLockRecordHandler> logger, IHelperService helperService) : IRequestHandler<HaveLockRecordCommand, Result>
    {
        public async Task<Result> Handle(HaveLockRecordCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                string result = await receptionService.HaveLockRecordAsync(command.ProductCode, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
