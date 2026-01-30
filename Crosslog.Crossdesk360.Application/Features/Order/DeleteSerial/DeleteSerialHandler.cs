using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.DeleteSerial
{
    public class DeleteSerialHandler(IOrderService orderService, ILogger<DeleteSerialHandler> logger, IHelperService helperService) : IRequestHandler<DeleteSerialCommand, Result>
    {
        public async Task<Result> Handle(DeleteSerialCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                await orderService.DeleteSerialAsync(command, cancellationToken);
                return Result.Success();
            }, logger);
        }
    }
}
