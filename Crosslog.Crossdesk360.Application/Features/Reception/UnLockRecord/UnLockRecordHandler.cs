using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UnLockRecord
{
    public class UnLockRecordHandler(IToolsService toolsService, ILogger<UnLockRecordHandler> logger, IHelperService helperService, IUserContext userContext) : IRequestHandler<UnLockRecordCommand, Result>
    {
        public async Task<Result> Handle(UnLockRecordCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await toolsService.UnLockRecordAsync(userContext.CustomerId, command.LockType, command.Identifiant, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
