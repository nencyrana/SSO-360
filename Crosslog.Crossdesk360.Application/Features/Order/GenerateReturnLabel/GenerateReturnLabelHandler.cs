using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GenerateReturnLabel
{
    public class GenerateReturnLabelHandler(IOrderService orderService, ILogger<GenerateReturnLabelHandler> logger, IMessageService messageService,IHelperService helperService) : IRequestHandler<GenerateReturnLabelCommand, Result>
    {
        public async Task<Result> Handle(GenerateReturnLabelCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.GenerateReturnLabelAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
