using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.CreateLitige
{
    public class CreateLitigeHandler(IOrderService orderService, ILogger<CreateLitigeHandler> logger, IMessageService messageService, IHelperService helperService) : IRequestHandler<CreateLitigeCommand, Result>
    {
        public async Task<Result> Handle(CreateLitigeCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.CreateLitigeAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
