using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GroupingOrders
{
    public class GroupingOrdersHandler(IOrderManagementService orderManagementService, IHelperService helperService, ILogger<GroupingOrdersHandler> logger)
            : IRequestHandler<GroupingOrdersCommand, Result>
    {
        public async Task<Result> Handle(GroupingOrdersCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.GroupingOrdersAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
