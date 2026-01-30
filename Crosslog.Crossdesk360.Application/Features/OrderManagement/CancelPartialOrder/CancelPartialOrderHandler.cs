using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.CancelPartialOrder
{
    public class CancelPartialOrderHandler(ILogger<CancelPartialOrderHandler> logger, IOrderManagementService orderManagementService, IHelperService helperService) : IRequestHandler<CancelPartialOrderCommand, Result>
    {
        public async Task<Result> Handle(CancelPartialOrderCommand query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderManagementService.CancelPartialOrderAsync(query, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
