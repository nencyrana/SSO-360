using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Abstractions.OrderServices;
using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Crosslog.Crossdesk360.Application.Features.Order.PrintSingleDocument
{
    public class PrintSingleDocumentHandler(IOrderService orderService, ILogger<PrintSingleDocumentHandler> logger,IHelperService helperService) : IRequestHandler<PrintSingleDocumentCommand, Result>
    {
        public async Task<Result> Handle(PrintSingleDocumentCommand command, CancellationToken cancellationToken)
        {
            return await helperService.ReturnResultAsync(async () =>
            {
                Result data = await orderService.PrintSingleDocumentAsync(command, cancellationToken);
                return data;
            }, logger);
        }
    }
}
