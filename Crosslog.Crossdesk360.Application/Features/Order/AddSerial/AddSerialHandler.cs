using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.AddSerial
{
    public class AddSerialHandler(IOrderService orderService, ILogger<AddSerialHandler> logger, IHelperService helperService) : IRequestHandler<AddSerialCommand, Result>
    {
        public async Task<Result> Handle(AddSerialCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.AddSerialAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
