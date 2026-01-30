using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Crosslog.Crossdesk360.Application.Features.Order.GetOrderDocumentPdf
{
    public class GetOrderDocumentPdfHandler(IOrderService orderService, ILogger<GetOrderDocumentPdfHandler> logger,IHelperService helperService) : IRequestHandler<GetOrderDocumentPdfQuery, Result>
    {
        public async Task<Result> Handle(GetOrderDocumentPdfQuery query, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result result = await orderService.GetOrderDocumentPdfAsync(query, cancellationToken);
                return result;
            }, logger);
        }
    }
}
