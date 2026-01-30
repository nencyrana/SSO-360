using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;
using static Crosslog.Crossdesk360.Domain.Shared.AppConsts;

namespace Crosslog.Crossdesk360.Application.Features.Order.RePrint
{
    public class RePrintHandler(IOrderService orderService, ILogger<RePrintHandler> logger,IHelperService helperService) : IRequestHandler<RePrintCommand, Result>
    {
        public async Task<Result> Handle(RePrintCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.RePrintAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
