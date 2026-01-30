using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetSerials
{
    public class GetSerialsHandler(IOrderService orderService, IMessageService messageService, ILogger<GetSerialsHandler> logger,IHelperService helperService) : IRequestHandler<GetSerialsQuery, Result>
    {
        public async Task<Result> Handle(GetSerialsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                List<Domain.Models.OrderSerialNumber> result = await orderService.GetSerialsAsync(query, cancellationToken);
                return Result.Success(result);
            }, logger);
        }
    }
}
