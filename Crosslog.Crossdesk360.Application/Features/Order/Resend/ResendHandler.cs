using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Application.Features.Order.RePrint;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.Order.Resend
{
    public class ResendHandler(IOrderService orderService, ILogger<ResendHandler> logger,IHelperService helperService) : IRequestHandler<ResendCommand, Result>
    {
        public async Task<Result> Handle(ResendCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.ResendAsync(command, cancellationToken);
                return result;
            }, logger);
        }
    }
}
    