using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetCarrierIncoterms
{
    public class GetCarrierIncotermsHandler(IOrderCarrierService orderCarrierService,
        IHelperService helperService,
        ILogger<GetCarrierIncotermsHandler> logger) : IRequestHandler<GetCarrierIncotermsQuery, Result>
    {
        public async Task<Result> Handle(GetCarrierIncotermsQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderCarrierService.GetCarrierIncotermsAsync(query, cancellationToken);
                return result;
            }, logger);
        }
    }
}
