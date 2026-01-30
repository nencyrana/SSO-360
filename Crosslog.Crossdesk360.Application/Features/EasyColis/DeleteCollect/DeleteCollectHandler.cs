using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.EasyColis.DeleteCollect
{
    public class DeleteCollectHandler(ICollectService collectService,
        IHelperService helperService,
        IUserContext userContext,
        ILogger<DeleteCollectHandler> logger)
        : IRequestHandler<DeleteCollectCommand, Result>
    {
        public async Task<Result> Handle(DeleteCollectCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                int customerId = userContext.CustomerId;
                Guid customerGuid = userContext.CustomerGuid;
                Result result = await collectService.DeleteCollectAsync(customerGuid, customerId, command.CollectNumber, cancellationToken);
                return result;
            }, logger);
        }
    }
}
