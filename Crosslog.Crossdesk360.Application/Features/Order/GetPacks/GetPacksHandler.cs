using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetPacks
{
    public class GetPacksHandler(ILogger<GetPacksHandler> logger, IOrderSharedService orderSharedService,IHelperService helperService) : IRequestHandler<GetPacksQuery, Result>
    {
        public async Task<Result> Handle(GetPacksQuery query, CancellationToken ctx)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderSharedService.GetPacksAsync(query, ctx);
                return result;
            }, logger);
        }
    }
}
