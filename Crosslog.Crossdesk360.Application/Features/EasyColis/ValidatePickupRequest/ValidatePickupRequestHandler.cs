using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.ValidatePickupRequest
{
    public class ValidatePickupRequestHandler(ICollectService collectService,
        IHelperService helperService,
        IUserContext userContext,
        ILogger<ValidatePickupRequestHandler> logger)
        : IRequestHandler<ValidatePickupRequestCommand, Result>
    {
        public async Task<Result> Handle(ValidatePickupRequestCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                string result = await collectService.ValidatePickupRequestAsync(customerId, command.CollectTemporaryId, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
