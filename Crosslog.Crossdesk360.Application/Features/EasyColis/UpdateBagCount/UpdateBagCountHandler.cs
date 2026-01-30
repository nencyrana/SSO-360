using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.UpdateBagCount
{
    public class UpdateBagCountHandler(ICollectService collectService,
        IHelperService helperService,
        IUserContext userContext,
        ILogger<UpdateBagCountHandler> logger)
        : IRequestHandler<UpdateBagCountCommand, Result>
    {
        public async Task<Result> Handle(UpdateBagCountCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                Guid customerGuid = userContext.CustomerGuid;
                string result = await collectService.UpdateBagCountAsync(customerGuid, customerId, command.Quantity, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
