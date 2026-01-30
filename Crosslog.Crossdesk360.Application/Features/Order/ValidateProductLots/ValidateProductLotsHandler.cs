using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.ValidateProductLots
{
    public class ValidateProductLotsHandler(IOrderService orderService,
        IHelperService helperService,
        ILogger<ValidateProductLotsHandler> logger) : IRequestHandler<ValidateProductLotsCommand, Result>
    {
        public async Task<Result> Handle(ValidateProductLotsCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderService.ValidateProductLotsAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
