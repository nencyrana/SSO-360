using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetDocument
{
    public class GetDocumentHandler(ILogger<GetDocumentHandler> logger, IOrderService orderService,IHelperService helperService) : IRequestHandler<GetDocumentQuery, Result>
    {
        public async Task<Result> Handle(GetDocumentQuery query, CancellationToken ctx)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.GetDocumentAsync(query);
                return result;
            }, logger);
        }
    }
}
